using System.Reflection;

namespace BasAutomation.Core;

public static partial class Utilities
{
    /// <summary>
    /// Converts a number to an excel column. 1 Based, so 1 = A, 27 = AA.
    /// </summary>
    /// <param name="columnNumber"></param>
    /// <returns></returns>
    public static string GetExcelColumnName(int columnNumber)
    {
        var columnName = "";

        while (columnNumber > 0)
        {
            var modulo = (columnNumber - 1) % 26;
            columnName = Convert.ToChar('A' + modulo) + columnName;
            columnNumber = (columnNumber - modulo) / 26;
        }

        return columnName;
    }

    /// <summary>
    /// Converts an Excel column name to a number. 1-based, so A = 1, AA = 27.
    /// </summary>
    /// <param name="columnName"></param>
    /// <returns></returns>
    public static int GetExcelColumnNumber(string columnName)
    {
        if (string.IsNullOrWhiteSpace(columnName))
            throw new ArgumentException("Column name cannot be null or empty.", nameof(columnName));

        var columnNumber = 0;
        var multiplier = 1;

        for (var i = columnName.Length - 1; i >= 0; i--)
        {
            var letter = columnName[i];
            if (letter < 'A' || letter > 'Z')
                throw new FormatException("Column name must contain only uppercase letters A-Z.");

            columnNumber += (letter - 'A' + 1) * multiplier;
            multiplier *= 26;
        }

        return columnNumber;
    }

    /// <summary>
    /// Returns the assembly DLL directory
    /// </summary>
    /// <param name="assembly"></param>
    /// <returns></returns>
    public static string GetDllFolder(System.Reflection.Assembly assembly)
    {
        var path = new Uri(assembly.Location).LocalPath;
        return Path.GetDirectoryName(path) ?? throw new ArgumentNullException(nameof(path));
    }
    
    /// <summary>
    /// Returns the executing assembly DLL directory
    /// </summary>
    /// <returns></returns>
    public static string GetDllFolder()
    {
        return GetDllFolder(Assembly.GetExecutingAssembly());
    }
}
