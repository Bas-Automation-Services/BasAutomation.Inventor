namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Replaces the default button auto-placement for a single ribbon panel.
/// </summary>
public interface IRibbonPanelOverride
{
    RibbonPanelTarget Target { get; }

    void Compose(RibbonPanelOverrideContext context);
}
