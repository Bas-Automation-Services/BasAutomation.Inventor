using BasAutomation.UI.Helpers;
using Inventor;
using Microsoft.Extensions.Logging;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Base class for plugins that add ribbon UI elements to Inventor.
/// </summary>
public abstract partial class RibbonPluginBase : PluginBase
{
    // Optional hooks, implemented in RibbonPluginBase.Commercial.cs (left out of the public build).
    partial void RegisterThirdPartyLicenses();
    partial void RegisterSharedCommands();
    partial void UnpublishFromSharedRegistry();

    private UserInterfaceEvents? uiEvents;

    /// <summary>
    /// Pack URI for the addin's shared UI resource dictionary
    /// (<c>BasAutomation.UI/Resources.xaml</c>). Defaults to the resolved URI of
    /// the shared UI assembly — its name is read from the actual loaded assembly
    /// (<see cref="WpfApplicationHelper"/> lives in it), so the per-addin
    /// <c>AssemblyName</c> rewrite from <c>Directory.Build.props</c>
    /// (<c>BasAutomation.UI</c> → <c>&lt;Addin&gt;.Shared.UI</c>) is handled
    /// automatically — no per-addin override needed. Override to <c>null</c> to
    /// skip the merge, or to a different dictionary.
    /// </summary>
    protected virtual Uri? SharedResourcesUri =>
        new Uri($"pack://application:,,,/{typeof(WpfApplicationHelper).Assembly.GetName().Name};component/Resources.xaml");

    /// <summary>
    /// Gets the list of command controls created by this plugin.
    /// </summary>
    protected readonly List<CommandControl> CommandControls = new();
    
    /// <summary>
    /// Gets the dictionary of button definitions created by this plugin.
    /// </summary>
    protected readonly Dictionary<string, ButtonDefinition> ButtonDefinitions = new();
    
    /// <summary>
    /// Gets the list of ribbon panels created by this plugin.
    /// </summary>
    protected readonly List<RibbonPanel> Panels = new();
    
    /// <summary>
    /// Gets the list of ribbon tabs created by this plugin.
    /// </summary>
    protected readonly List<RibbonTab> Tabs = new();
    
    /// <summary>
    /// Gets the list of command definitions for this plugin.
    /// </summary>
    protected readonly List<CommandDefinition> CommandDefinitions = new();

    /// <summary>
    /// Gets the list of module-provided panel overrides.
    /// </summary>
    protected readonly List<IRibbonPanelOverride> ModulePanelOverrides = new();

    /// <summary>
    /// Gets the list of host-provided panel overrides.
    /// </summary>
    protected readonly List<IRibbonPanelOverride> HostPanelOverrides = new();

    /// <summary>
    /// Initializes the plugin: registers third-party licences (commercial build),
    /// merges the addin's shared resource dictionary into App.Resources,
    /// hooks UI events, and loads command/panel definitions.
    /// </summary>
    protected override void Initialize()
    {
        RegisterThirdPartyLicenses();

        // Must precede SharedResourcesUri: constructing the WPF Application is what
        // registers the pack:// URI scheme. Under Inventor 2024 (no native .NET host)
        // nothing has touched WPF yet, so building the pack URI in the getter would
        // throw UriFormatException before EnsureSharedResourcesMerged could create it.
        // No-op on 2025+, where Inventor's host already created an Application.
        WpfApplicationHelper.EnsureApplication();

        if (SharedResourcesUri is { } uri)
        {
            WpfApplicationHelper.EnsureSharedResourcesMerged(uri);
        }

        // Hook up UI events
        uiEvents = app.UserInterfaceManager.UserInterfaceEvents;
        uiEvents.OnResetRibbonInterface += uiEvents_OnResetRibbonInterface;

        // Load command definitions
        LoadCommandDefinitions();
        LoadHostPanelOverrides();

        // Shared commands every add-in gets for free (commercial build: Docs + Support).
        RegisterSharedCommands();
    }

    /// <summary>
    /// Loads the command definitions for this plugin.
    /// </summary>
    protected abstract void LoadCommandDefinitions();

    /// <summary>
    /// Loads host-specific panel overrides.
    /// </summary>
    /// <summary>
    /// The provider a service-aware command initializes against. Default:
    /// the host's root container (standalone addins — one module, one
    /// container). Suite hosts override to hand each command its owning
    /// module's private container.
    /// </summary>
    protected virtual IServiceProvider GetCommandServices(CommandDefinition commandDefinition)
        => appHost!.Services;

    protected virtual void LoadHostPanelOverrides()
    {
    }

    /// <summary>
    /// Adds all commands to the Inventor user interface.
    /// </summary>
    protected override void AddToUserInterface()
    {
        var panelOverrides = BuildPanelOverrideLookup();
        var placementsByPanel = new Dictionary<RibbonPanelTarget, List<(CommandDefinition CommandDefinition, ButtonDefinition ButtonDefinition, RibbonLocation Location)>>();

        foreach (var commandDef in CommandDefinitions)
        {
            try
            {
                // Initialize service-aware commands with the service provider.
                // Virtual seam: suite hosts route each command to its OWNING
                // module's container instead of the root.
                if (commandDef.Command is ServiceAwareInventorCommandBase serviceAwareCommand)
                {
                    serviceAwareCommand.Initialize(GetCommandServices(commandDef));
                }

                // Create button definition if it's a button command
                ButtonDefinition? buttonDef = null;
                if (commandDef.Command is IInventorButtonCommand buttonCommand)
                {
                    // Check if already exists
                    if (!ButtonDefinitions.TryGetValue(buttonCommand.InternalName, out buttonDef))
                    {
                        PurgeStaleButtonDefinition(buttonCommand.InternalName);
                        buttonDef = CreateButtonDefinition(buttonCommand);
                        ButtonDefinitions[buttonCommand.InternalName] = buttonDef;

                        AddOnExecuteHandler(buttonDef, buttonCommand);
                    }
                }

                // Add to each ribbon location
                foreach (var location in commandDef.RibbonLocations)
                {
                    if (buttonDef == null)
                    {
                        continue;
                    }

                    var panelTarget = RibbonPanelTarget.FromLocation(location);
                    if (!placementsByPanel.TryGetValue(panelTarget, out var placements))
                    {
                        placements = new List<(CommandDefinition, ButtonDefinition, RibbonLocation)>();
                        placementsByPanel[panelTarget] = placements;
                    }

                    placements.Add((commandDef, buttonDef, location));
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to register command {commandDef.Command.DisplayName}");
            }
        }

        foreach (var (panelTarget, placements) in placementsByPanel)
        {
            var location = placements[0].Location;
            var panel = RetrieveOrCreatePanel(location.Panel.DisplayName, location.Panel.InternalName, location.Tab, location.Environment);
            if (panel == null)
            {
                continue;
            }

            if (panelOverrides.TryGetValue(panelTarget, out var panelOverride))
            {
                try
                {
                    panelOverride.Compose(new RibbonPanelOverrideContext(app, panel, ButtonDefinitions, CommandControls));
                    logger.LogInformation("Applied panel override for {Environment}/{Tab}/{Panel}", panelTarget.Environment, panelTarget.TabInternalName, panelTarget.PanelInternalName);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to apply panel override for {Environment}/{Tab}/{Panel}", panelTarget.Environment, panelTarget.TabInternalName, panelTarget.PanelInternalName);
                }

                continue;
            }

            foreach (var placement in placements)
            {
                AddCommandToRibbon(placement.CommandDefinition, placement.ButtonDefinition, placement.Location, panel);
            }
        }
    }

    private Dictionary<RibbonPanelTarget, IRibbonPanelOverride> BuildPanelOverrideLookup()
    {
        var lookup = new Dictionary<RibbonPanelTarget, IRibbonPanelOverride>();

        foreach (var panelOverride in ModulePanelOverrides)
        {
            lookup[panelOverride.Target] = panelOverride;
        }

        foreach (var panelOverride in HostPanelOverrides)
        {
            lookup[panelOverride.Target] = panelOverride;
        }

        return lookup;
    }

    private void AddOnExecuteHandler(ButtonDefinition buttonDef, IInventorButtonCommand buttonCommand)
    {
        buttonDef.OnExecute += (e) =>
        {
            try
            {
                if (buttonCommand.CanExecute())
                {
                    logger.LogDebug($"Executing command: {buttonCommand.DisplayName}");
                    buttonCommand.Execute();
                }
                else
                {
                    logger.LogWarning($"Command {buttonCommand.DisplayName} cannot execute in current context");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Error executing command {buttonCommand.DisplayName}");
            }
        };
    }

    private ButtonDefinition CreateButtonDefinition(IInventorButtonCommand buttonCommand)
    {
        // Name the command whose icon didn't resolve. The converter substitutes a stand-in
        // so the button still reaches the ribbon, but a silent stand-in is how a broken icon
        // resource survives for months — so say which command, and from which assembly.
        if (buttonCommand.Icon is null)
        {
            logger.LogWarning(
                "Command {Command} ({Type} in {Assembly}) has no icon — its icon resource resolved to null. " +
                "Using a stand-in icon.",
                buttonCommand.DisplayName,
                buttonCommand.GetType().FullName,
                buttonCommand.GetType().Assembly.GetName().Name);
        }

        // Inventor draws the standard icon in a 16 px slot without scaling, so handing it the
        // icon's default (32 px) frame showed only its top-left quarter on small buttons.
        // Each slot gets the icon's own frame of that size.
        var icon = buttonCommand.Icon;
        return app.CommandManager.ControlDefinitions.AddButtonDefinition(
            buttonCommand.DisplayName,
            buttonCommand.InternalName,
            buttonCommand.Classification,
            AddInClientId,
            buttonCommand.Description,
            buttonCommand.ToolTip,
            PictureDispConverter.ToIPictureDisp(icon is null ? null! : new System.Drawing.Icon(icon, 16, 16)),
            PictureDispConverter.ToIPictureDisp(icon is null ? null! : new System.Drawing.Icon(icon, 32, 32)),
            buttonCommand.ButtonDisplay
        );
    }

    private void PurgeStaleButtonDefinition(string internalName)
    {
        try
        {
            var existing = app.CommandManager.ControlDefinitions[internalName];
            if (existing != null
                && string.Equals(existing.ClientId, AddInClientId, StringComparison.OrdinalIgnoreCase))
            {
                existing.Delete();
                logger.LogDebug("Purged stale button definition {Name}", internalName);
            }
        }
        catch
        {
            // No existing definition — nothing to purge.
        }
    }

    private void AddCommandToRibbon(CommandDefinition commandDef, ButtonDefinition? buttonDef, RibbonLocation location, RibbonPanel? panel = null)
    {
        if (buttonDef == null) return;

        try
        {
            panel ??= RetrieveOrCreatePanel(location.Panel.DisplayName, location.Panel.InternalName, location.Tab, location.Environment);
            if (panel == null)
            {
                return;
            }

            // Reuse persisted control if it survived from a previous session;
            // the recreated ButtonDefinition re-binds by internalName.
            var control = TryGetExistingControl(panel, buttonDef.InternalName)
                          ?? panel.CommandControls.AddButton(
                              buttonDef,
                              commandDef.UseLargeIcon,
                              commandDef.ShowText
                          );

            if (!CommandControls.Contains(control))
            {
                CommandControls.Add(control);
            }

            var ribbonName = GetRibbonName(location.Environment);
            logger.LogInformation($"Added {commandDef.Command.DisplayName} to {ribbonName}/{location.Tab.DisplayName}/{location.Panel.DisplayName}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"Failed to add {commandDef.Command.DisplayName} to ribbon at {location.Tab.DisplayName}/{location.Panel.DisplayName}");
        }
    }

    private static CommandControl? TryGetExistingControl(RibbonPanel panel, string internalName)
    {
        try
        {
            return panel.CommandControls[internalName];
        }
        catch
        {
            return null;
        }
    }

    protected string GetRibbonName(RibbonEnvironment environment)
    {
        return environment switch
        {
            RibbonEnvironment.ZeroDoc => "ZeroDoc",
            RibbonEnvironment.Part => "Part",
            RibbonEnvironment.Assembly => "Assembly",
            RibbonEnvironment.Drawing => "Drawing",
            _ => throw new ArgumentException($"Unknown ribbon environment: {environment}")
        };
    }

    /// <summary>
    /// Deactivates the plugin. Two cases handled differently:
    /// <list type="bullet">
    ///   <item><description>Inventor shutdown — the COM server is tearing down, so we let
    ///   Inventor remove the ribbon UI itself and only release our own references.</description></item>
    ///   <item><description>Addin-only deactivation (e.g. Addin Manager unchecked) — Inventor
    ///   keeps running, so we explicitly remove the controls and button definitions we created
    ///   and remove panels/tabs only when no other source still contributes content to them.</description></item>
    /// </list>
    /// </summary>
    public override void Deactivate()
    {
        UnpublishFromSharedRegistry();

        if (uiEvents != null)
        {
            try
            {
                uiEvents.OnResetRibbonInterface -= uiEvents_OnResetRibbonInterface;
            }
            catch
            {
                // Inventor proxy may already be dead during shutdown.
            }
            uiEvents = null;
        }

        if (IsInventorUiAvailable())
        {
            RemoveOwnedRibbonUi();
        }

        CommandControls.Clear();
        ButtonDefinitions.Clear();
        Panels.Clear();
        Tabs.Clear();
        CommandDefinitions.Clear();
        ModulePanelOverrides.Clear();
        HostPanelOverrides.Clear();

        base.Deactivate();
    }

    private bool IsInventorUiAvailable()
    {
        try
        {
            _ = app.UserInterfaceManager.Ribbons;
            return true;
        }
        catch
        {
            return false;
        }
    }

    private void RemoveOwnedRibbonUi()
    {
        foreach (var ctrl in CommandControls)
        {
            try
            {
                ctrl.Delete();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to delete button control {ctrl.DisplayName}");
            }
        }

        foreach (var buttonDef in ButtonDefinitions.Values)
        {
            try
            {
                buttonDef.Delete();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to delete button definition");
            }
        }

        foreach (var panel in Panels)
        {
            if (HasRemainingContent(panel))
            {
                logger.LogDebug("Leaving panel {Name} — still in use by other sources", panel.DisplayName);
                continue;
            }

            try
            {
                panel.Delete();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to delete panel {panel.DisplayName}");
            }
        }

        foreach (var tab in Tabs)
        {
            if (HasRemainingContent(tab))
            {
                logger.LogDebug("Leaving tab {Name} — still in use by other sources", tab.DisplayName);
                continue;
            }

            try
            {
                tab.Delete();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to delete tab {tab.DisplayName}");
            }
        }
    }

    private static bool HasRemainingContent(RibbonPanel panel)
    {
        try
        {
            return panel.CommandControls.Count > 0;
        }
        catch
        {
            // Couldn't read state — be conservative and leave the panel alone.
            return true;
        }
    }

    private static bool HasRemainingContent(RibbonTab tab)
    {
        try
        {
            return tab.RibbonPanels.Count > 0;
        }
        catch
        {
            return true;
        }
    }

    private void uiEvents_OnResetRibbonInterface(NameValueMap context)
    {
        AddToUserInterface();
    }

    /// <summary>
    /// Retrieves an existing ribbon panel or creates a new one.
    /// </summary>
    /// <param name="displayName">The display name of the panel.</param>
    /// <param name="internalName">The internal name of the panel.</param>
    /// <param name="ribbonTab">The ribbon tab to add the panel to.</param>
    /// <returns>The ribbon panel.</returns>
    protected RibbonPanel RetrieveOrCreatePanel(string displayName, string internalName, RibbonTab ribbonTab)
    {
        // Try direct lookup by internal name
        try
        {
            var panel = ribbonTab.RibbonPanels[internalName];
            if (panel != null)
            {
                logger.LogDebug($"Retrieved existing panel {internalName}");
                TrackIfOwned(panel);
                return panel;
            }
        }
        catch
        {
            // ignored — panel may not exist yet
        }

        // Try to create the panel
        try
        {
            var panel = ribbonTab.RibbonPanels.Add(displayName, internalName, AddInClientId);
            logger.LogDebug($"Created new panel {internalName}");
            Panels.Add(panel);
            return panel;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, $"Failed to create panel {internalName}, searching by iteration...");
        }

        // Fallback: Inventor may have cached the panel from a previous session.
        // The index lookup can fail even though the panel still exists internally.
        // Iterate to find it.
        try
        {
            foreach (RibbonPanel panel in ribbonTab.RibbonPanels)
            {
                if (panel.InternalName == internalName)
                {
                    logger.LogDebug($"Found cached panel {internalName} by iteration");
                    TrackIfOwned(panel);
                    return panel;
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"Failed to iterate panels on tab {ribbonTab.DisplayName}");
        }

        return null;
    }

    private void TrackIfOwned(RibbonPanel panel)
    {
        try
        {
            if (string.Equals(panel.ClientId, AddInClientId, StringComparison.OrdinalIgnoreCase)
                && !Panels.Contains(panel))
            {
                Panels.Add(panel);
            }
        }
        catch
        {
            // Panel COM proxy unavailable — leave untracked.
        }
    }

    /// <summary>
    /// Retrieves an existing ribbon panel or creates a new one for the specified location.
    /// </summary>
    protected RibbonPanel? RetrieveOrCreatePanel(string displayName, string internalName, RibbonTabDefinition tabDefinition, RibbonEnvironment environment)
    {
        var ribbon = TryGetRibbon(environment);
        if (ribbon == null)
        {
            return null;
        }

        var tab = RetrieveOrCreateTab(tabDefinition.DisplayName, tabDefinition.InternalName, ribbon);
        return tab == null ? null : RetrieveOrCreatePanel(displayName, internalName, tab);
    }

    /// <summary>
    /// Retrieves an existing ribbon tab or creates a new one.
    /// </summary>
    /// <param name="displayName">The display name of the tab.</param>
    /// <param name="internalName">The internal name of the tab.</param>
    /// <param name="inventorRibbon">The Inventor ribbon to add the tab to.</param>
    /// <returns>The ribbon tab.</returns>
    protected RibbonTab RetrieveOrCreateTab(string displayName, string internalName, Ribbon inventorRibbon)
    {
        try
        {
            var tab = inventorRibbon.RibbonTabs[internalName];
            if (tab != null)
            {
                logger.LogDebug($"Retrieved existing tab {internalName}");
                TrackIfOwned(tab);
                return tab;
            }
        }
        catch
        {
            // ignored — tab may not exist yet
        }

        try
        {
            var tab = inventorRibbon.RibbonTabs.Add(displayName, internalName, AddInClientId);
            logger.LogDebug($"Created new tab {internalName}");
            Tabs.Add(tab);
            return tab;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, $"Failed to create tab {internalName}, searching by iteration...");
        }

        // Fallback: iterate to find a cached tab from a previous session
        try
        {
            foreach (RibbonTab tab in inventorRibbon.RibbonTabs)
            {
                if (tab.InternalName == internalName)
                {
                    logger.LogDebug($"Found cached tab {internalName} by iteration");
                    TrackIfOwned(tab);
                    return tab;
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"Failed to iterate tabs on ribbon");
        }

        return null;
    }

    private void TrackIfOwned(RibbonTab tab)
    {
        try
        {
            if (string.Equals(tab.ClientId, AddInClientId, StringComparison.OrdinalIgnoreCase)
                && !Tabs.Contains(tab))
            {
                Tabs.Add(tab);
            }
        }
        catch
        {
            // Tab COM proxy unavailable — leave untracked.
        }
    }

    /// <summary>
    /// Returns the ribbon for the given environment when available.
    /// </summary>
    protected Ribbon? TryGetRibbon(RibbonEnvironment environment)
    {
        try
        {
            return app.UserInterfaceManager.Ribbons[GetRibbonName(environment)];
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Finds an existing command control by internal name at the specified location.
    /// </summary>
    protected CommandControl? FindCommandControl(RibbonLocation location, string internalName)
    {
        var panel = RetrieveOrCreatePanel(location.Panel.DisplayName, location.Panel.InternalName, location.Tab, location.Environment);
        if (panel == null)
        {
            return null;
        }

        try
        {
            return panel.CommandControls[internalName];
        }
        catch
        {
            return null;
        }
    }
}
