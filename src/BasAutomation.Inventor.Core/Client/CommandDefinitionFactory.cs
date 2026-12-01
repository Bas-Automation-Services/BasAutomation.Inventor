using System.Reflection;
using BasAutomation.Logging;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Factory class for discovering and instantiating CommandDefinition objects from a given assembly.
/// </summary>
/// <param name="assembly">The assembly to search for CommandDefinition types.</param>
public class CommandDefinitionFactory(Assembly assembly) : LoggableBase
{
    private readonly Assembly targetAssembly = assembly ?? throw new ArgumentNullException(nameof(assembly));

    /// <summary>
    /// Searches the target assembly for non-abstract CommandDefinition types and instantiates them.
    /// </summary>
    /// <returns>An enumerable of loaded CommandDefinition instances.</returns>
    public IEnumerable<CommandDefinition> GetCommandDefinitions()
    {
        var type = typeof(CommandDefinition);
        var types = targetAssembly.GetTypes()
            .Where(t => type.IsAssignableFrom(t))
            .Where(t => t is { IsClass: true, IsAbstract: false });

        var definitions = new List<CommandDefinition>();

        logger.LogInformation($"Searching for command definitions in assembly: {targetAssembly.GetName().Name}");

        foreach (var definitionType in types)
        {
            try
            {
                var definition = (CommandDefinition)Activator.CreateInstance(definitionType);
                definitions.Add(definition);
                logger.LogInformation($"  - Loaded: {definition.Command.DisplayName}");
            }
            catch (Exception ex)
            {
                logger.LogError($"Failed to create instance of {definitionType.Name}", ex);
            }
        }

        logger.LogInformation($"Total command definitions loaded: {definitions.Count}");

        return definitions;
    }
}