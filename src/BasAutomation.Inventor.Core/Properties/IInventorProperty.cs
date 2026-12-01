namespace BasAutomation.Inventor.Core.Properties;

public interface IInventorProperty
{
    public PropertyType Type { get; }
    public string Name { get; }
    public string? Expression { get; }
}
