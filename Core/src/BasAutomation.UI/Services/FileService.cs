using System.IO;
using BasAutomation.Core;

namespace BasAutomation.UI.Services;

/// <summary>
/// Defines a service for reading and writing JSON files.
/// </summary>
/// <remarks>
/// This interface provides methods for file I/O operations with JSON serialization,
/// commonly used for saving and loading application settings or data.
/// </remarks>
public interface IFileService
{
    /// <summary>
    /// Reads and deserializes a JSON file to an object of type T.
    /// </summary>
    /// <typeparam name="T">The type to deserialize to.</typeparam>
    /// <param name="path">The full path to the file.</param>
    /// <returns>The deserialized object, or default(T) if the file doesn't exist.</returns>
    T? Read<T>(string path);

    /// <summary>
    /// Reads and deserializes a JSON file to an object of type T.
    /// </summary>
    /// <typeparam name="T">The type to deserialize to.</typeparam>
    /// <param name="folderPath">The folder containing the file.</param>
    /// <param name="fileName">The name of the file.</param>
    /// <returns>The deserialized object, or default(T) if the file doesn't exist.</returns>
    T? Read<T>(string folderPath, string fileName);

    /// <summary>
    /// Serializes and saves an object to a JSON file.
    /// </summary>
    /// <typeparam name="T">The type of the object to serialize.</typeparam>
    /// <param name="path">The full path where the file should be saved.</param>
    /// <param name="content">The object to serialize and save.</param>
    void Save<T>(string path, T content);

    /// <summary>
    /// Serializes and saves an object to a JSON file.
    /// </summary>
    /// <typeparam name="T">The type of the object to serialize.</typeparam>
    /// <param name="folderPath">The folder where the file should be saved.</param>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="content">The object to serialize and save.</param>
    void Save<T>(string folderPath, string fileName, T content);

    /// <summary>
    /// Deletes a file if it exists.
    /// </summary>
    /// <param name="path">The full path to the file to delete.</param>
    void Delete(string path);

    /// <summary>
    /// Deletes a file if it exists.
    /// </summary>
    /// <param name="folderPath">The folder containing the file.</param>
    /// <param name="fileName">The name of the file to delete.</param>
    void Delete(string folderPath, string fileName);
}

/// <summary>
/// Implementation of IFileService that uses JSON serialization for file operations.
/// </summary>
/// <remarks>
/// This service serializes through <see cref="Json"/> (System.Text.Json) and automatically creates
/// directories if they don't exist when saving files.
/// </remarks>
public class FileService : IFileService
{
    /// <summary>
    /// Reads and deserializes a JSON file to an object of type T.
    /// </summary>
    /// <typeparam name="T">The type to deserialize to.</typeparam>
    /// <param name="path">The full path to the file.</param>
    /// <returns>The deserialized object, or default(T) if the file doesn't exist.</returns>
    public T? Read<T>(string path)
    {
        return Read<T>(Path.GetDirectoryName(path), Path.GetFileName(path));
    }

    /// <summary>
    /// Reads and deserializes a JSON file to an object of type T.
    /// </summary>
    /// <typeparam name="T">The type to deserialize to.</typeparam>
    /// <param name="folderPath">The folder containing the file.</param>
    /// <param name="fileName">The name of the file.</param>
    /// <returns>The deserialized object, or default(T) if the file doesn't exist.</returns>
    public T? Read<T>(string folderPath, string fileName)
    {
        var path = Path.Combine(folderPath, fileName);
        if (File.Exists(path))
        {
            return path.Load<T>();
        }

        return default;
    }

    /// <summary>
    /// Serializes and saves an object to a JSON file.
    /// Overwrites the file if it already exists.
    /// </summary>
    /// <typeparam name="T">The type of the object to serialize.</typeparam>
    /// <param name="path">The full path where the file should be saved.</param>
    /// <param name="content">The object to serialize and save.</param>
    public void Save<T>(string path, T content)
    {
        Save<T>(Path.GetDirectoryName(path), Path.GetFileName(path), content);
    }

    /// <summary>
    /// Serializes and saves an object to a JSON file.
    /// Creates the directory if it doesn't exist and overwrites the file if it already exists.
    /// </summary>
    /// <typeparam name="T">The type of the object to serialize.</typeparam>
    /// <param name="folderPath">The folder where the file should be saved.</param>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="content">The object to serialize and save.</param>
    public void Save<T>(string folderPath, string fileName, T content)
    {
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var path = Path.Combine(folderPath, fileName);
        content.Save(path);
    }

    /// <summary>
    /// Deletes a file if it exists.
    /// </summary>
    /// <param name="path">The full path to the file to delete.</param>
    public void Delete(string path)
    {
        Delete(Path.GetDirectoryName(path), Path.GetFileName(path));
    }

    /// <summary>
    /// Deletes a file if it exists. Does nothing if the file doesn't exist.
    /// </summary>
    /// <param name="folderPath">The folder containing the file.</param>
    /// <param name="fileName">The name of the file to delete.</param>
    public void Delete(string folderPath, string fileName)
    {
        if (fileName != null && File.Exists(Path.Combine(folderPath, fileName)))
        {
            File.Delete(Path.Combine(folderPath, fileName));
        }
    }
}
