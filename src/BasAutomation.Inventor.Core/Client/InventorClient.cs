using System.IO;
using Inventor;
using Application = Inventor.Application;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// This class hosts the inventor client. Connect should always be called on initialization of any app,
/// so Application is not null. The class provides some utilities and often used defaults while working
/// with the Inventor Application object. It can be imported as using static InventorClient to access its
/// members anywhere. 
/// </summary>
public static class InventorClient
{
    public static Application Application
    {
        get;
        private set;
    }

    public static string AddInClientID
    {
        get;
        private set;
    }

    public static string AddInClientIdFormatted => "{" + AddInClientID + "}";
    
    #region Shortcuts
    public static List<Document> Documents => Application.Documents.Cast<Document>().ToList();
    public static DesignProject? ActiveProject => Application.DesignProjectManager.ActiveDesignProject;
    public static string ProjectDirectory => ActiveProject != null ? System.IO.Path.GetDirectoryName(ActiveProject.FullFileName) : string.Empty;
    public static TransientObjects TO => Application.TransientObjects;
    public static TransientGeometry TG => Application.TransientGeometry;
    public static TransientBRep BR => Application.TransientBRep;
    public static FileInfo? ActiveDocumentPath
    {
        get
        {
            if (Application == null) return null;
            if (Application.ActiveDocument == null) return null;

            return new(Application.ActiveDocument.FullFileName);

        }
    }

    /// <summary>
    /// The <see cref="DocumentTypeEnum"/> of Inventor's active document, or
    /// <c>null</c> when nothing is active. Safe to call frequently from a
    /// command's CanExecute — swallows transient COM failures (Inventor busy
    /// or shutting down) and never throws.
    /// </summary>
    public static DocumentTypeEnum? ActiveDocumentType
    {
        get
        {
            try
            {
                return Application?.ActiveDocument?.DocumentType;
            }
            catch
            {
                return null;
            }
        }
    }

    /// <summary>
    /// True when Inventor currently has an active document. Hosts gate their
    /// "Add active document" source action on this so it can't fire with
    /// nothing open. Never throws.
    /// </summary>
    public static bool HasActiveDocument => ActiveDocumentType is not null;

    /// <summary>
    /// Full path of Inventor's active document, or <c>null</c> when nothing is
    /// active or it has never been saved (no file on disk yet). The picker behind
    /// every host's "Add active document" source button. Never throws.
    /// </summary>
    public static string? ActiveDocumentFullFileName
    {
        get
        {
            try
            {
                var fullFileName = Application?.ActiveDocument?.FullFileName;
                return string.IsNullOrEmpty(fullFileName) ? null : fullFileName;
            }
            catch
            {
                return null;
            }
        }
    }

    /// <summary>
    /// True when the active document has changes not yet saved to disk — hosts
    /// that read the file rather than the open document warn on this. Never throws.
    /// </summary>
    public static bool ActiveDocumentHasUnsavedChanges
    {
        get
        {
            try
            {
                return Application?.ActiveDocument?.Dirty == true;
            }
            catch
            {
                return false;
            }
        }
    }
    #endregion

    #region Constants

    private const string appId = "Inventor.Application";

    public const double Tolerance = 0.0001;

    /// <summary>
    /// Path to Inventor's current default drawing template (carries the
    /// standard titleblock + border). Resolved against the *connected* Inventor
    /// version so it never points at an old-version template (which would pop a
    /// migration dialog) or a hardcoded path.
    /// <para>Resolution order: <see cref="FileManager.GetTemplateFile(DocumentTypeEnum, SystemOfMeasureEnum)"/>
    /// first; when that returns empty (observed on some 2026 setups), fall back
    /// to <c>FileOptions.TemplatesPath\Standard.idw</c> — the running version's
    /// templates folder, e.g. <c>...\Autodesk\Inventor 2026\Templates\en-US\</c>.
    /// Returns empty only if neither resolves.</para>
    /// </summary>
    public static string DrawingTemplate => ResolveDefaultTemplate(
        DocumentTypeEnum.kDrawingDocumentObject, "Standard.idw");

    /// <summary>Path to Inventor's current default part template. See <see cref="DrawingTemplate"/> for resolution details.</summary>
    public static string PartTemplate => ResolveDefaultTemplate(
        DocumentTypeEnum.kPartDocumentObject, "Standard.ipt");

    /// <summary>Path to Inventor's current default assembly template. See <see cref="DrawingTemplate"/> for resolution details.</summary>
    public static string AssemblyTemplate => ResolveDefaultTemplate(
        DocumentTypeEnum.kAssemblyDocumentObject, "Standard.iam");

    /// <summary>
    /// Resolves a default template for the connected Inventor version. Prefers
    /// the FileManager API; falls back to the running version's templates folder
    /// (<c>FileOptions.TemplatesPath</c>) so we never resolve "" (blank doc, no
    /// titleblock) or an old-version template that needs migration.
    /// </summary>
    private static string ResolveDefaultTemplate(DocumentTypeEnum docType, string defaultFileName)
    {
        var app = Application;

        var viaApi = app.FileManager.GetTemplateFile(docType, SystemOfMeasureEnum.kMetricSystemOfMeasure);
        if (!string.IsNullOrWhiteSpace(viaApi) && System.IO.File.Exists(viaApi))
        {
            return viaApi;
        }

        var templatesFolder = app.FileOptions.TemplatesPath;
        if (!string.IsNullOrWhiteSpace(templatesFolder))
        {
            var candidate = System.IO.Path.Combine(templatesFolder, defaultFileName);
            if (System.IO.File.Exists(candidate))
            {
                return candidate;
            }
        }

        return string.Empty;
    }

    public const string PartExtension = ".ipt";

    public const string AssemblyExtension = ".iam";

    public const string DrawingExtension = ".idw";

    #endregion
    
    #region Connecting

    /// <summary>True when THIS process created the <see cref="Application"/> (via a
    /// dedicated <see cref="Start"/> / <see cref="ConnectDedicated"/> / fallback in
    /// <see cref="ConnectOrStart"/>) and is therefore responsible for quitting it.
    /// When we merely attached to an already-running Inventor this stays false, so
    /// <see cref="Disconnect"/> never quits an instance we don't own.</summary>
    private static bool _ownsApplication;

    /// <summary>True when the owned instance was started headless (no window). Lets
    /// <see cref="DisconnectIfHeadless"/> leave a visible dedicated run open for
    /// inspection while still tearing down invisible automation runs.</summary>
    private static bool _startedHeadless;

    public static void Initialize(Application app, string addInClientId)
    {
        Application = app;
        AddInClientID = addInClientId;
        _ownsApplication = false;
    }

    public static void Connect()
    {
        try
        {
            Application = (Application)Marshal.GetActiveObject(appId);
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"No inventor session active!", ex);
        }

        _ownsApplication = false;
    }

    public static void ConnectOrStart()
    {
        try
        {
            Application = (Application)Marshal.GetActiveObject(appId);
            _ownsApplication = false;
        }
        catch
        {
            StartNewSession();
        }

    }

    public static void Start(bool visible)
    {
        StartNewSession(visible);
    }

    /// <summary>
    /// Starts a PRIVATE, dedicated Inventor instance owned by this process — the
    /// parallel-safe way to automate: multiple processes / git worktrees can each
    /// run their own instance without fighting over one shared session in the ROT.
    /// Headless by default (no window, fastest, lets many runs go side by side);
    /// pass <paramref name="headless"/> = false to watch the window. Tear it down
    /// with <see cref="Disconnect"/> or <see cref="DisconnectIfHeadless"/>.
    /// </summary>
    public static void ConnectDedicated(bool headless = true)
    {
        StartNewSession(visible: !headless);
        _startedHeadless = headless;
    }

    private static void StartNewSession(bool visible = true)
    {
        try
        {
            var invAppType = Type.GetTypeFromProgID(appId);

            Application = (Application)Activator.CreateInstance(invAppType);
            Application.Visible = visible;
            _ownsApplication = true;
            _startedHeadless = !visible;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to connect to {appId}", ex);
        }
    }

    /// <summary>
    /// Quits the Inventor instance this process started (dedicated mode) and clears
    /// the handle. No-op when we attached to an existing session — we never quit an
    /// instance we don't own.
    /// </summary>
    public static void Disconnect()
    {
        if (_ownsApplication && Application != null)
        {
            try { Application.Quit(); } catch { /* already gone */ }
        }

        Application = null;
        _ownsApplication = false;
        _startedHeadless = false;
    }

    /// <summary>Quits the owned instance only when it was started headless — leaves a
    /// visible dedicated run open after the process exits so it can be inspected.</summary>
    public static void DisconnectIfHeadless()
    {
        if (_ownsApplication && _startedHeadless)
        {
            Disconnect();
        }
    }

    public static void Quit()
    {
        Application.Quit();
    }

    #endregion

    #region ActiveDocument
    /// <summary>
    /// Returns the active document of a certain type. Throws error when
    /// the wrong type or nothing is active. 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static T? TryGetActiveEditDocument<T>()
    {
        var doc = GetActiveEditDocument();

        try
        {
            var typedDoc = (T)doc;
            return typedDoc;
        }
        catch (Exception ex)
        {
            var message = $"No {typeof(T)} active";
            throw new Exception(message, ex);
        }
    }

    public static Document GetActiveEditDocument()
    {
        if (Application == null)
        {
            throw new ApplicationException("Inventor Application was null, make sure the .Connect() method is called and that Inventor is opened");
        }

        var doc = Application.ActiveEditDocument;
        if (doc == null)
        {
            throw new ArgumentNullException("No document active");
        }

        return (Document)doc;
    }

    /// <summary>
    /// Returns the active document of a certain type. Returns null 
    /// when not active or wrong type.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static T? GetActiveEditDocument<T>()
    {
        try
        {
            return TryGetActiveEditDocument<T>();
        }
        catch
        {
            return default(T);
        }
    }

    public static AssemblyDocument GetActiveAssembly()
    {
        return TryGetActiveEditDocument<AssemblyDocument>()!;
    }

    public static PartDocument GetActivePart()
    {
        return TryGetActiveEditDocument<PartDocument>()!;
    }

    public static DrawingDocument GetActiveDrawing()
    {
        return TryGetActiveEditDocument<DrawingDocument>()!;
    }

    #endregion

    #region Create
    public static PartDocument CreatePart(bool visible)
    {
        var docType = DocumentTypeEnum.kPartDocumentObject;
        var template = GetDefaultTemplate(docType, PartTemplate);

        return (PartDocument)Application.Documents.Add(DocumentTypeEnum.kPartDocumentObject,
            template, visible);
    }

    public static AssemblyDocument CreateAssembly(bool visible)
    {
        var docType = DocumentTypeEnum.kAssemblyDocumentObject;
        var template = GetDefaultTemplate(docType, AssemblyTemplate);

        return (AssemblyDocument)Application.Documents.Add(DocumentTypeEnum.kAssemblyDocumentObject,
            template, visible);
    }

    public static DrawingDocument CreateDrawing(bool visible)
    {
        var docType = DocumentTypeEnum.kDrawingDocumentObject;
        var template = GetDefaultTemplate(docType, DrawingTemplate);

        return (DrawingDocument)Application.Documents.Add(DocumentTypeEnum.kDrawingDocumentObject,
            template, visible);
    }

    #endregion

    #region Open
    public static PartDocument OpenPart(string path, bool visible = true)
    {
        if (System.IO.Path.GetExtension(path) != ".ipt") { throw new ArgumentException($"Not a part: {path}"); }
        return (PartDocument)Application.Documents.Open(path, visible);
    }

    public static AssemblyDocument OpenAssembly(string path, bool visible = true)
    {
        if (System.IO.Path.GetExtension(path) != ".iam") { throw new ArgumentException($"Not an assembly: {path}"); }
        return (AssemblyDocument)Application.Documents.Open(path, visible);
    }

    public static DrawingDocument OpenDrawing(string path, bool visible = true)
    {
        var extension = System.IO.Path.GetExtension(path);
        if (extension != ".idw" && extension != ".dwg") { throw new ArgumentException($"Not a drawing: {path}"); }

        return (DrawingDocument)Application.Documents.Open(path, visible);
    }

    /// <summary>
    /// Opens a model document without the caller having to know its type up
    /// front — for flows that act on a mixed set of parts and assemblies. The
    /// typed <see cref="OpenPart"/> / <see cref="OpenAssembly"/> keep their
    /// extension guards for callers that genuinely require one kind.
    /// </summary>
    public static Document OpenModel(string path, bool visible = true)
    {
        var extension = System.IO.Path.GetExtension(path);
        if (extension != ".ipt" && extension != ".iam") { throw new ArgumentException($"Not a part or assembly: {path}"); }

        return (Document)Application.Documents.Open(path, visible);
    }
    #endregion

    #region Utilities
    public static void CloseAllDocuments()
    {
        Documents.ForEach(x =>
        {
            try
            {
                x.Close(true);
            }
            catch (Exception)
            {
                // ignored
            }
        });
    }

    public static string GetTypeName(object obj)
    {
        return Microsoft.VisualBasic.Information.TypeName(obj);
    }

    private static string GetDefaultTemplate(DocumentTypeEnum docType, string preferredTemplate)
    {
        var template = preferredTemplate;
        if (!System.IO.File.Exists(preferredTemplate))
        {
            template = Application.FileManager.GetTemplateFile(docType, SystemOfMeasureEnum.kMetricSystemOfMeasure);
        }

        return template;
    }

    public static ComponentOccurrence PickOccurrence()
    {
        return (ComponentOccurrence)Application.CommandManager.Pick(SelectionFilterEnum.kAssemblyLeafOccurrenceFilter,
            "Pick an occurrence");
    }

    #endregion

    #region ApplicationAddins

    /// <summary>
    /// Returns an AddIn by its id, just the GUID, no curly braces.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static ApplicationAddIn GetAddIn(string id)
    {
        var addIn = Application.ApplicationAddIns.ItemById["{" + id + "}"];
        if (addIn == null)
        {
            throw new ArgumentException($"AddIn with id {id} not found");
        }
        return addIn;
    }

    public static ApplicationAddIn GetILogicAddin()
    {
        return GetAddIn("3BDD8D79-2179-4B11-8A5A-257B1C0263AC");
    }

    #endregion

    public static void RunRule(Document document, string ruleName)
    {
        var iLogicAddin = GetILogicAddin();
        var auto = (dynamic)iLogicAddin.Automation;
        auto.RunRule(document, ruleName);
    }
}