using System.Reflection;
using System.Runtime.Loader;
// Inventor's namespace contains Path/File/Environment/etc. types that collide with System.IO
// and System. Bring in only the COM interfaces we need via aliases so System.* stays unambiguous.
using ApplicationAddInServer = Inventor.ApplicationAddInServer;
using ApplicationAddInSite = Inventor.ApplicationAddInSite;

namespace BasAutomation.Inventor.Loader.Client;

/// <summary>
/// Default-ALC entry point for an Inventor add-in. Owns a private
/// <see cref="AssemblyLoadContext"/>, loads the add-in's real implementation
/// (<c>RibbonPluginBase</c>-derived) into it on first <see cref="Activate"/>,
/// and forwards every <see cref="ApplicationAddInServer"/> call across the
/// boundary.
/// </summary>
/// <remarks>
/// <para>
/// This class is the only piece of an add-in that lives in the default
/// <see cref="AssemblyLoadContext"/>. It deliberately depends on nothing other
/// than <c>Autodesk.Inventor.Interop</c> and <c>System.*</c> so that the CLR's
/// transitive load of the COM-registered assembly does not drag any of the
/// add-in's "fat" dependencies (BasAutomation.*, CommunityToolkit.Mvvm,
/// Microsoft.Extensions.*, Syncfusion, etc.) into the default ALC.
/// </para>
/// <para>
/// Each concrete add-in declares a tiny shim:
/// <code>
/// [ComVisible(true)]
/// [Guid("...")]
/// public class Plugin : RibbonPluginShim
/// {
///     protected override string ImplementationAssemblyName =&gt; "MyAddin.Implementation";
///     protected override string ImplementationTypeName     =&gt; "MyAddin.Implementation.Plugin";
/// }
/// </code>
/// The implementation assembly and all its transitive dependencies must live
/// in a <c>runtime/</c> subfolder next to the shim DLL.
/// </para>
/// </remarks>
public abstract class RibbonPluginShim : ApplicationAddInServer
{
    private readonly object lockObj = new();
    private AddinLoadContext? loadContext;
    private ApplicationAddInServer? inner;
    private string? logFolder;

    /// <summary>
    /// Simple name of the implementation assembly (without <c>.dll</c>), resolved
    /// relative to <c>&lt;shim-folder&gt;/runtime/</c>. Defaults to
    /// <c>&lt;Addin&gt;.Implementation</c>, derived from the shim's namespace
    /// (<c>&lt;Addin&gt;.Addin</c>) — by convention every addin's shim lives in
    /// <c>&lt;Addin&gt;.Addin</c> and its implementation in
    /// <c>&lt;Addin&gt;.Implementation</c>, so no per-addin override is needed.
    /// Override only for a non-conventional layout.
    /// </summary>
    protected virtual string ImplementationAssemblyName => $"{AddinName}.Implementation";

    /// <summary>
    /// Fully qualified type name of the implementation's plugin class — a public,
    /// parameterless-constructible subclass of <see cref="ApplicationAddInServer"/>.
    /// Defaults to <c>&lt;ImplementationAssemblyName&gt;.Plugin</c>
    /// (e.g. <c>MyAddin.Implementation.Plugin</c>).
    /// </summary>
    protected virtual string ImplementationTypeName => $"{ImplementationAssemblyName}.Plugin";

    /// <summary>
    /// The addin's short name, derived from the concrete shim type's namespace
    /// (<c>&lt;Addin&gt;.Addin</c>). Drives the implementation assembly/type name
    /// defaults above.
    /// </summary>
    private string AddinName
    {
        get
        {
            var ns = GetType().Namespace ?? GetType().Assembly.GetName().Name ?? string.Empty;
            const string suffix = ".Addin";
            return ns.EndsWith(suffix, StringComparison.Ordinal)
                ? ns.Substring(0, ns.Length - suffix.Length)
                : ns;
        }
    }

    private string ShimAssemblyName => GetType().Assembly.GetName().Name ?? "Addin";

    /// <inheritdoc/>
    public void Activate(ApplicationAddInSite addInSiteObject, bool firstTime)
    {
        EnsureInnerLoaded(addInSiteObject.Application.SoftwareVersion.Major);
        inner!.Activate(addInSiteObject, firstTime);
    }

    /// <inheritdoc/>
    public void Deactivate()
    {
        try
        {
            inner?.Deactivate();
        }
        finally
        {
            inner = null;
            // Note: loadContext is left alive intentionally (isCollectible: false).
            // Unloading mid-process is fragile and unnecessary for the Inventor
            // session lifecycle - the add-in is reactivated only when Inventor
            // re-launches the process.
        }
    }

    /// <inheritdoc/>
    public void ExecuteCommand(int commandId)
    {
        inner?.ExecuteCommand(commandId);
    }

    /// <inheritdoc/>
    public object Automation => inner?.Automation!;

    private void EnsureInnerLoaded(int inventorMajor)
    {
        if (inner != null)
        {
            return;
        }

        lock (lockObj)
        {
            if (inner != null)
            {
                return;
            }

            try
            {
                var shimAssembly = GetType().Assembly;
                var shimDir = Path.GetDirectoryName(shimAssembly.Location)
                              ?? throw new InvalidOperationException(
                                  "Shim assembly location is unavailable; cannot locate runtime/ folder.");

                // The shim sits at <addin>\Contents\<inventor-version>\; the implementation
                // and its dependency graph live in a sibling per-TFM folder at
                // <addin>\Contents\common\<tfm>\runtime\. The same DLLs serve every
                // Inventor release on the same TFM (net8 for 2024-2026, net10 for 2027),
                // so sharing them avoids the 4x duplicate-payload that per-version runtime/
                // folders produced. Chosen by Inventor release, not .NET version - see RuntimeFolder.
                var tfm = RuntimeFolder.TfmFor(inventorMajor);
                var runtimeDir = Path.GetFullPath(
                    Path.Combine(shimDir, "..", "common", tfm, "runtime"));
                var implPath = Path.Combine(runtimeDir, ImplementationAssemblyName + ".dll");
                logFolder ??= LoaderLogFolder.For(runtimeDir, ShimAssemblyName);

                if (!File.Exists(implPath))
                {
                    throw new FileNotFoundException(
                        $"Implementation assembly not found at expected path '{implPath}'. " +
                        $"Ensure the implementation project's build output is deployed into '{runtimeDir}'.",
                        implPath);
                }

                LogBootstrap($"Creating ALC for {ImplementationAssemblyName}; runtimeDir={runtimeDir}");

                loadContext = new AddinLoadContext(
                    name: ImplementationAssemblyName,
                    implementationAssemblyPath: implPath,
                    // The context that COM-activated the shim: the default ALC when
                    // Inventor hosts .NET natively (2025+), the isolated comhost ALC
                    // on 2024. COM-boundary assemblies (interop, stdole, ...) must
                    // resolve from here so their type identity unifies with the shim's.
                    hostContext: AssemblyLoadContext.GetLoadContext(shimAssembly)
                                 ?? AssemblyLoadContext.Default);

                // WPF's pack URI resolver (BaseUriHelper.GetLoadedAssembly) calls
                // Assembly.Load against the default ALC and ignores assemblies loaded
                // into custom ALCs. Hook Default.Resolving so requests for assemblies
                // we own (the add-in's own UI assemblies, shared libraries) get answered from
                // our private ALC instead of failing with FileNotFoundException.
                AssemblyLoadContext.Default.Resolving += ResolveFromInnerAlc;

                var implAssembly = loadContext.LoadFromAssemblyPath(implPath);

                var implType = implAssembly.GetType(ImplementationTypeName, throwOnError: true)!;

                var instance = Activator.CreateInstance(implType)
                               ?? throw new InvalidOperationException(
                                   $"Activator.CreateInstance returned null for '{ImplementationTypeName}'.");

                if (instance is not ApplicationAddInServer asServer)
                {
                    throw new InvalidCastException(
                        $"Type '{ImplementationTypeName}' must implement Inventor.ApplicationAddInServer. " +
                        $"This usually means the implementation references a different copy of " +
                        $"Autodesk.Inventor.Interop than the shim - check that Inventor.Interop is " +
                        $"deferred to the default ALC by AddinLoadContext.");
                }

                inner = asServer;

                LogBootstrap($"Loaded {ImplementationTypeName} from {implPath}");
            }
            catch (Exception ex)
            {
                LogBootstrap($"FAILED to bootstrap ALC: {ex}");
                throw;
            }
        }
    }

    /// <summary>
    /// Bridges <see cref="AssemblyLoadContext.Default"/>'s resolution failures over to
    /// the inner ALC. WPF's <c>pack://application:,,,/&lt;asm&gt;;component/...</c> URIs
    /// call <see cref="Assembly.Load(AssemblyName)"/> against the default context,
    /// which does not enumerate assemblies loaded into custom ALCs - so without this
    /// shim, every XAML resource lookup that points at an inner-ALC assembly fails.
    /// </summary>
    /// <remarks>
    /// We match by simple name and major version only (see <see cref="AssemblyVersionMatch"/>),
    /// mirroring WPF's pack-URI lookup (which requests
    /// the assembly's compiled-in version - typically <c>x.y.z.65535</c> when only a
    /// 3-part <c>AssemblyVersion</c> was set - and would otherwise reject our exact-
    /// version 4-part metadata). Multi-addin coexistence: each addin's shim registers
    /// its own handler. Handlers are invoked in registration order; for shared library
    /// names the first handler that returns a non-null
    /// match wins, but every addin ships its own copy under its own private ALC so the
    /// only assemblies a given handler can return are the ones already loaded in its
    /// own context - effectively scoping resolution to the calling addin.
    /// </remarks>
    /// <remarks>
    /// We deliberately do NOT translate the requested name (e.g. mapping
    /// <c>BasAutomation.X</c> to the addin-renamed <c>&lt;Addin&gt;.Shared.X</c>):
    /// the CLR's <c>ValidateAssemblyNameWithSimpleName</c> rejects any return value
    /// whose simple name doesn't match the request and surfaces it as
    /// <see cref="FileLoadException"/>. Source code that needs to reference the
    /// renamed assemblies must use the renamed simple name (cross-assembly XAML
    /// pack URIs) or compute it at runtime via reflection (self-referencing pack
    /// URIs in the renamed assembly's own code).
    /// </remarks>
    /// <summary>
    /// Simple names this thread is currently resolving through
    /// <see cref="ResolveFromInnerAlc"/>. A load we forward to the inner ALC can
    /// legitimately fail there, fall back to the default ALC, and re-raise
    /// <c>Default.Resolving</c> for the same name - answering that re-entrant
    /// request would recurse without bound (observed as a StackOverflowException
    /// on Inventor 2024, whose default ALC cannot resolve host-style assemblies).
    /// Bailing out lets the original load fail with an ordinary, debuggable
    /// FileNotFoundException instead.
    /// </summary>
    [ThreadStatic]
    private static HashSet<string>? resolvesInFlight;

    private Assembly? ResolveFromInnerAlc(AssemblyLoadContext context, AssemblyName name)
    {
        var alc = loadContext;
        if (alc == null || string.IsNullOrEmpty(name.Name))
        {
            return null;
        }

        var inFlight = resolvesInFlight ??= new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!inFlight.Add(name.Name!))
        {
            LogBootstrap($"Resolve cycle broken for '{name.Name}' (requested by {context.Name ?? "?"})");
            return null;
        }

        try
        {
            return ResolveFromInnerAlcCore(alc, name);
        }
        finally
        {
            inFlight.Remove(name.Name!);
        }
    }

    private Assembly? ResolveFromInnerAlcCore(AddinLoadContext alc, AssemblyName name)
    {
        // CRITICAL: only respond for assemblies our add-in's deps graph actually
        // owns. Default.Resolving fires for *every* failed default-ALC load in the
        // process - including loads originating from Inventor or other add-ins. If
        // we eagerly answer those with our private copies (e.g. a runtime/-shipped
        // Newtonsoft.Json), the requesting context ends up with a type from our ALC
        // that's incompatible with anything in its own ALC, and Inventor crashes.
        var ownedPath = alc.FindOwnedAssemblyPath(name);
        if (ownedPath == null)
        {
            return null;
        }

        // Same simple name is not enough: another add-in built against a different
        // major version (RestSharp 106 vs our 112) gets an API it doesn't know and
        // fails with TypeLoadException. Leave such requests to their own resolution.
        var ownedVersion = AssemblyName.GetAssemblyName(ownedPath).Version;
        if (!AssemblyVersionMatch.IsCompatible(name.Version, ownedVersion))
        {
            LogBootstrap($"Not answering '{name.FullName}': we ship {ownedVersion}");
            return null;
        }

        // Match an already-loaded assembly first (cheap, avoids re-resolving the
        // dependency graph). Match by simple name to absorb the version mismatch
        // between WPF's pack-URI lookups (which inflate 3-part AssemblyVersions to
        // x.y.z.65535) and the inner ALC's actual loaded version.
        foreach (var loaded in alc.Assemblies)
        {
            if (string.Equals(loaded.GetName().Name, name.Name, StringComparison.OrdinalIgnoreCase))
            {
                return loaded;
            }
        }

        // Not loaded yet. WPF triggers eager loads for XAML-namespace lookups
        // (XmlnsDefinitionAttribute) and pack-URI assembly references on first use,
        // long before any IL execution forces them in. Defer to the inner ALC's own
        // resolution chain so it probes runtime/ via AssemblyDependencyResolver.
        try
        {
            return alc.LoadFromAssemblyName(name);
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

    /// <summary>
    /// Writes a single line to <c>loader.log</c> in the add-in's logs folder
    /// (<c>%APPDATA%\&lt;AppConfig:AppDataFolder&gt;\logs</c>, see <see cref="LoaderLogFolder"/>).
    /// Uses bare <see cref="File"/> APIs so that loader bootstrap failures are
    /// debuggable without depending on Serilog or any logging library that lives
    /// in the inner ALC.
    /// </summary>
    private void LogBootstrap(string message)
    {
        try
        {
            // logFolder is resolved once the runtime folder is known; before that (shim location
            // unavailable) only the appsettings-less fallback is possible.
            var folder = logFolder ?? LoaderLogFolder.FromAppSettings(null, ShimAssemblyName,
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
            Directory.CreateDirectory(folder);
            var logPath = Path.Combine(folder, "loader.log");
            File.AppendAllText(logPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {message}{Environment.NewLine}");
        }
        catch
        {
            // Logging is best-effort - never let it propagate.
        }
    }
}
