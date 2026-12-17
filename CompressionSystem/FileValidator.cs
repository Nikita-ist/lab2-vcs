namespace CompressionSystem;

/// <summary>Проверки файлов, которые используются несколькими модулями.</summary>
public static class FileValidator
{
    /// <summary>Проверяет, что путь задан и файл существует.</summary>
    /// <param name="path">Путь к файлу.</param>
    /// <returns><c>true</c>, если файл существует.</returns>
    public static bool Exists(string path)
    {
        return !string.IsNullOrWhiteSpace(path) && File.Exists(path);
    }

    /// <summary>Возвращает размер файла в байтах.</summary>
    /// <param name="path">Путь к файлу.</param>
    /// <returns>Размер файла в байтах.</returns>
    /// <exception cref="FileNotFoundException">Файл не существует.</exception>
    public static long GetSize(string path)
    {
        if (!Exists(path))
        {
            throw new FileNotFoundException("Файл не найден", path);
        }

        return new FileInfo(path).Length;
    }
}
