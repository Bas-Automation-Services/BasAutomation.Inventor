using Inventor;

namespace BasAutomation.Inventor.Core.Client;

/// <summary>
/// Defines a command for use in Autodesk Inventor with classification support.
/// </summary>
public interface IInventorCommand : ICommand, IDisplayable, IDescriptive
{
    /// <summary>
    /// Gets the classification type of the command in Inventor.
    /// </summary>
    CommandTypesEnum Classification { get; }
}