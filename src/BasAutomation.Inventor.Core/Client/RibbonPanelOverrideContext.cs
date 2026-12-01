using Inventor;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Provides helper methods for composing a ribbon panel override.
/// </summary>
public sealed class RibbonPanelOverrideContext
{
    private readonly Application app;
    private readonly Dictionary<string, ButtonDefinition> buttonDefinitions;
    private readonly List<CommandControl> commandControls;

    internal RibbonPanelOverrideContext(
        Application app,
        RibbonPanel panel,
        Dictionary<string, ButtonDefinition> buttonDefinitions,
        List<CommandControl> commandControls)
    {
        this.app = app;
        Panel = panel;
        this.buttonDefinitions = buttonDefinitions;
        this.commandControls = commandControls;
    }

    public RibbonPanel Panel { get; }

    public bool TryGetButtonDefinition(string internalName, out ButtonDefinition? buttonDefinition)
        => buttonDefinitions.TryGetValue(internalName, out buttonDefinition);

    public ButtonDefinition GetRequiredButtonDefinition(string internalName)
    {
        if (!buttonDefinitions.TryGetValue(internalName, out var buttonDefinition))
        {
            throw new InvalidOperationException($"Button definition '{internalName}' was not registered.");
        }

        return buttonDefinition;
    }

    public CommandControl AddButton(string internalName, bool useLargeIcon, bool showText)
    {
        var control = Panel.CommandControls.AddButton(
            GetRequiredButtonDefinition(internalName),
            useLargeIcon,
            showText);

        commandControls.Add(control);
        return control;
    }

    public CommandControl AddSplitButton(string splitInternalName, IEnumerable<string> childInternalNames, bool useLargeIcon)
    {
        var splitDefinition = GetRequiredButtonDefinition(splitInternalName);
        var children = CreateChildDefinitionCollection(childInternalNames);
        var control = Panel.CommandControls.AddSplitButton(splitDefinition, children, useLargeIcon);

        commandControls.Add(control);
        return control;
    }

    public CommandControl AddSplitButtonMRU(IEnumerable<string> childInternalNames, bool useLargeIcon)
    {
        var children = CreateChildDefinitionCollection(childInternalNames);
        var control = Panel.CommandControls.AddSplitButtonMRU(children, useLargeIcon);

        commandControls.Add(control);
        return control;
    }

    public CommandControl AddSeparator()
    {
        var control = Panel.CommandControls.AddSeparator();
        commandControls.Add(control);
        return control;
    }

    private ObjectCollection CreateChildDefinitionCollection(IEnumerable<string> childInternalNames)
    {
        var children = app.TransientObjects.CreateObjectCollection();

        foreach (var childInternalName in childInternalNames)
        {
            children.Add(GetRequiredButtonDefinition(childInternalName));
        }

        return children;
    }
}
