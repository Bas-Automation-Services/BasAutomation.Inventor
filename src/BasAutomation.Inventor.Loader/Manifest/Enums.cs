namespace BasAutomation.Inventor.Loader.Manifest;

/// <summary>
/// Maps to the integer values that Inventor's add-in registrar expects in the
/// <c>&lt;LoadBehavior&gt;</c> element of an <c>.addin</c> manifest. Numeric values
/// are part of the wire format - do not renumber.
/// </summary>
public enum LoadBehavior
{
    /// <summary>Loaded the first time Inventor activates the add-in (registered ProgID requested).</summary>
    Standard = 0,

    /// <summary>Loaded only when explicitly requested (on-demand activation).</summary>
    OnDemand = 1,

    /// <summary>Loaded as soon as Inventor starts (deferred to startup completion).</summary>
    Deferred = 2,
}

/// <summary>
/// Inventor add-in type. Only <see cref="Standard"/> is supported by the registrar today.
/// Serializes as a string attribute on the root <c>&lt;Addin&gt;</c> element.
/// </summary>
public enum AddinType
{
    Standard,
}

/// <summary>
/// Boolean-as-integer flag used by Inventor for <c>LoadOnStartUp</c>,
/// <c>UserUnloadable</c>, and <c>Hidden</c>. Numeric values are part of the wire format.
/// </summary>
public enum Tristate
{
    No = 0,
    Yes = 1,
}
