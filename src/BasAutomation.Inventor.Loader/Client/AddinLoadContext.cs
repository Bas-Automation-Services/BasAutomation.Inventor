using System.Reflection;
using System.Runtime.Loader;

namespace BasAutomation.Inventor.Loader.Client;

/// <summary>
/// Private <see cref="AssemblyLoadContext"/> that resolves an add-in's implementation
/// assembly and its transitive dependencies from a private <c>runtime/</c> folder,
/// keeping them out of the default ALC where they would otherwise collide with
/// Inventor's own assemblies and with other add-ins' copies of shared libraries.
/// </summary>
/// <remarks>
/// Resolution order for any requested <see cref="AssemblyName"/>:
/// <list type="number">
///   <item>If the name is a COM-boundary assembly (Inventor interop, stdole, the
///         AdWebServices wrapper), load it from the shim's own context so type identity
///         on types like <c>Application</c> and <c>ApplicationAddInSite</c> is shared
///         with the shim - the default ALC on Inventor 2025+, the isolated comhost ALC
///         on 2024 (where the default ALC cannot resolve them at all).</item>
///   <item>If the name belongs to a runtime/SDK assembly (System.*, WPF), return
///         <see langword="null"/> so the runtime defers to the default context, which
///         resolves it from the shared framework on every Inventor version.</item>
///   <item>If the name is a third-party WPF control library (<see cref="SharedWpfAssemblies"/>)
///         that is already loaded in the process, reuse that copy - WPF can only cope with
///         one type per control across all add-ins.</item>
///   <item>Ask the <see cref="AssemblyDependencyResolver"/> (driven by the implementation
///         assembly's <c>.deps.json</c>) for an absolute path. If found, load it.</item>
///   <item>Fall back to probing <c>&lt;runtimeDir&gt;\&lt;name&gt;.dll</c> for assemblies
///         that ship loose alongside the implementation but aren't in the deps graph
///         (e.g. content-style binaries copied via <c>None Update</c>).</item>
///   <item>Otherwise return <see langword="null"/> and let the runtime's normal fallback
///         (default ALC, then <see cref="FileNotFoundException"/>) take over.</item>
/// </list>
/// </remarks>
internal sealed class AddinLoadContext : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver resolver;
    private readonly string runtimeDir;
    private readonly string? neutralRuntimeDir;
    private readonly AssemblyLoadContext hostContext;

    public AddinLoadContext(string name, string implementationAssemblyPath, AssemblyLoadContext hostContext)
        : base(name, isCollectible: false)
    {
        this.hostContext = hostContext;
        resolver = new AssemblyDependencyResolver(implementationAssemblyPath);
        runtimeDir = Path.GetDirectoryName(implementationAssemblyPath)
                     ?? throw new ArgumentException(
                         $"Implementation assembly path '{implementationAssemblyPath}' has no directory.",
                         nameof(implementationAssemblyPath));

        // Three-tier shared runtime layout: <addin>\Contents\common\runtime\ holds
        // assemblies that are byte-identical across both .NET TFMs (typically netstandard2.0
        // 3rd-party libs like Newtonsoft.Json), and <addin>\Contents\common\<tfm>\runtime\
        // holds assemblies that differ between net8 and net10. Compute the neutral folder
        // by walking two folders up from the per-TFM runtime/ and back into runtime/.
        // Skipped if the dedup pass left no neutral folder (build without dedup) -
        // the directory existence check below treats that as "no neutral tier".
        var commonDir = Path.GetDirectoryName(Path.GetDirectoryName(runtimeDir));
        if (commonDir != null)
        {
            var candidate = Path.Combine(commonDir, "runtime");
            if (Directory.Exists(candidate))
            {
                neutralRuntimeDir = candidate;
            }
        }
    }

    /// <summary>
    /// Path of this add-in's own copy of the requested assembly: listed in the
    /// implementation's <c>.deps.json</c>, or shipped loose in its <c>runtime/</c>
    /// (or neutral <c>common\runtime</c>) folder. <see langword="null"/> when the add-in
    /// doesn't carry it. Used by <see cref="Load"/> and by the shim's
    /// <see cref="AssemblyLoadContext.Default"/> resolver hook, which must never satisfy
    /// Inventor's or another add-in's load request from our private folder.
    /// </summary>
    public string? FindOwnedAssemblyPath(AssemblyName name)
    {
        if (string.IsNullOrEmpty(name.Name))
        {
            return null;
        }

        // The post-build neutral-tier dedup pass moves byte-identical assemblies out of
        // the per-TFM runtime/ folder without rewriting deps.json, so a resolved path
        // can point at a file that has since been relocated - verify it still exists.
        var resolvedPath = resolver.ResolveAssemblyToPath(name);
        if (resolvedPath != null && File.Exists(resolvedPath))
        {
            return resolvedPath;
        }

        var fileName = name.Name + ".dll";
        var tfmProbe = Path.Combine(runtimeDir, fileName);
        if (File.Exists(tfmProbe))
        {
            return tfmProbe;
        }

        if (neutralRuntimeDir != null)
        {
            var neutralProbe = Path.Combine(neutralRuntimeDir, fileName);
            if (File.Exists(neutralProbe))
            {
                return neutralProbe;
            }
        }

        return null;
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        // COM-boundary assemblies must come from the context that loaded the shim so
        // type identity is shared with it. On Inventor 2025+ the shim lives in the
        // default ALC and the native .NET host provides these there; on 2024 the shim
        // is COM-activated into its own isolated comhost ALC, and the default ALC has
        // NO way to resolve them (no native host) - blind-deferring there made the
        // failed load re-enter the shim's Default.Resolving bridge and recurse until
        // StackOverflow. Ask the shim's context directly instead: its dependency
        // resolver serves them from the per-version shim folder on 2024, and on 2025+
        // it IS the default ALC, preserving today's behavior.
        if (IsComIdentityAssembly(assemblyName))
        {
            return IsWebServicesWrapper(assemblyName)
                ? LoadWebServicesWrapper(assemblyName)
                : LoadFromHostContext(assemblyName);
        }

        if (ShouldDeferToDefault(assemblyName))
        {
            return null;
        }

        if (SharedWpfAssemblies.IsShared(assemblyName.Name) &&
            SharedWpfAssemblies.FindLoaded(assemblyName) is { } shared)
        {
            return shared;
        }

        var path = FindOwnedAssemblyPath(assemblyName);
        return path != null ? LoadFromAssemblyPath(path) : null;
    }

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
    {
        var resolvedPath = resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
        return resolvedPath != null
            ? LoadUnmanagedDllFromPath(resolvedPath)
            : IntPtr.Zero;
    }

    /// <summary>
    /// COM/interop assemblies whose type identity must be shared with the shim
    /// (otherwise an Inventor-supplied <c>Application</c> instance wouldn't be
    /// assignable to "our" <c>Application</c> type). Resolved from the shim's own
    /// load context - see <see cref="Load"/>.
    /// </summary>
    private static bool IsComIdentityAssembly(AssemblyName name)
    {
        return name.Name is "Autodesk.Inventor.Interop"
            or "stdole"
            or "AddinNETFramework.AdWebServicesWrapper"
            or "AdWebServicesWrapper";
    }

    private static bool IsWebServicesWrapper(AssemblyName name) =>
        name.Name is "AddinNETFramework.AdWebServicesWrapper" or "AdWebServicesWrapper";

    /// <summary>
    /// Autodesk's entitlement wrapper, which every licence check needs. It ships in
    /// Inventor's own Bin folder and the add-in deliberately doesn't carry a copy (on
    /// 2025+), relying on the host context to supply it. That only works when Inventor
    /// happens to be able to resolve it at that moment - a customer on Inventor 2027
    /// got FileNotFoundException for AdWebServicesWrapper and was refused a licence.
    /// So: take the host context's copy when it has one, otherwise load Inventor's own
    /// file from the running Inventor.exe's folder into that same context, keeping one
    /// copy with one type identity.
    /// </summary>
    private Assembly? LoadWebServicesWrapper(AssemblyName name)
    {
        try
        {
            return hostContext.LoadFromAssemblyName(name);
        }
        catch (FileNotFoundException)
        {
            // Not resolvable by the host context right now - fall through to Bin.
        }

        var inventorBin = Path.GetDirectoryName(Environment.ProcessPath);
        var path = inventorBin is null ? null : Path.Combine(inventorBin, name.Name + ".dll");
        return path is not null && File.Exists(path)
            ? hostContext.LoadFromAssemblyPath(path)
            : null;
    }

    private Assembly? LoadFromHostContext(AssemblyName name)
    {
        if (hostContext == Default)
        {
            // Shim lives in the default ALC (Inventor 2025+): plain deferral, the
            // native host provides the assembly there.
            return null;
        }

        try
        {
            return hostContext.LoadFromAssemblyName(name);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (FileLoadException)
        {
            return null;
        }
        catch (BadImageFormatException)
        {
            return null;
        }
    }

    private static bool ShouldDeferToDefault(AssemblyName name)
    {
        var simpleName = name.Name;
        if (string.IsNullOrEmpty(simpleName))
        {
            return false;
        }

        // Runtime/framework types ship with the shared framework, which the default
        // ALC resolves on every Inventor version (incl. 2024's comhost-bootstrapped
        // runtime). Loading private copies here would duplicate the BCL/WPF and break
        // type identity across the boundary.
        if (simpleName == "mscorlib" ||
            simpleName == "netstandard" ||
            simpleName == "WindowsBase" ||
            simpleName == "PresentationCore" ||
            simpleName == "PresentationFramework")
        {
            return true;
        }

        // The shared runtime assemblies. Loading System.* into a private ALC would
        // duplicate the BCL and break interop with Inventor's process state.
        if (simpleName.StartsWith("System.", StringComparison.Ordinal) ||
            simpleName == "System" ||
            simpleName.StartsWith("Microsoft.Win32.", StringComparison.Ordinal) ||
            simpleName.StartsWith("Microsoft.CSharp", StringComparison.Ordinal) ||
            simpleName.StartsWith("Microsoft.VisualBasic", StringComparison.Ordinal))
        {
            return true;
        }

        return false;
    }
}
