using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using Newtonsoft.Json;
using Serilog;

namespace CompressionSystem;

/// <summary>
/// Основной модуль. Зависит ТОЛЬКО от абстракции ICompressor
/// (внедрение зависимостей через конструктор).
/// </summary>
public class ArchiveManager
{
    private readonly IReadOnlyList<ICompressor> _compressors;

    /// <summary>Создаёт менеджер архивов.</summary>
    /// <param name="compressors">Набор алгоритмов сжатия.</param>
    public ArchiveManager(IEnumerable<ICompressor> compressors)
    {
        ArgumentNullException.ThrowIfNull(compressors);
        _compressors = compressors.ToList();

        if (_compressors.Count == 0)
        {
            Log.Warning("ArchiveManager создан без единого компрессора");
        }
    }

    /// <summary>Сжимает файл всеми алгоритмами и проверяет результат распаковкой.</summary>
    /// <param name="sourceFile">Путь к исходному файлу.</param>
    /// <param name="outputDir">Папка для архивов.</param>
    /// <returns>Результаты по каждому алгоритму.</returns>
    /// <exception cref="FileNotFoundException">Исходный файл не найден.</exception>
    /// <exception cref="CompressionException">Алгоритм не смог обработать данные.</exception>
    public IReadOnlyList<CompressionResult> CompressAll(string sourceFile, string outputDir)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceFile);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDir);

        if (!FileValidator.Exists(sourceFile))
        {
            Log.Error("Исходный файл не найден: {File}", sourceFile);
            throw new FileNotFoundException("Исходный файл не найден", sourceFile);
        }

        Directory.CreateDirectory(outputDir);
        long originalSize = FileValidator.GetSize(sourceFile);
        var results = new List<CompressionResult>(_compressors.Count);

        Log.Information(
            "Обработка файла {File} ({Size} байт), алгоритмов: {Count}",
            sourceFile,
            originalSize,
            _compressors.Count);

        foreach (var compressor in _compressors)
        {
            results.Add(CompressWith(compressor, sourceFile, outputDir, originalSize));
        }

        return results;
    }

    /// <summary>Сохраняет список результатов в JSON (Newtonsoft.Json).</summary>
    /// <param name="results">Результаты сжатия.</param>
    /// <param name="path">Путь к JSON-файлу.</param>
    /// <exception cref="IOException">Не удалось записать файл (исключение логирует вызывающий код).</exception>
    /// <exception cref="UnauthorizedAccessException">Нет прав на запись в указанное место.</exception>
    [SuppressMessage(
        "Major Code Smell",
        "S2325:Methods and properties that don't access instance data should be static",
        Justification = "Метод остаётся экземплярным: это публичный API менеджера, он вызывается через объект (в том числе в тестах).")]
    public void SaveResultsToJson(IEnumerable<CompressionResult> results, string path)
    {
        ArgumentNullException.ThrowIfNull(results);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        string json = JsonConvert.SerializeObject(results, Formatting.Indented);
        File.WriteAllText(path, json);
        Log.Information("Результаты сохранены в {Path}", path);
    }

    private static CompressionResult CompressWith(
        ICompressor compressor,
        string sourceFile,
        string outputDir,
        long originalSize)
    {
        string outPath = Path.Combine(outputDir, Path.GetFileName(sourceFile) + compressor.Extension);
        Log.Debug("[{Algorithm}] Выходной файл: {Path}", compressor.Name, outPath);

        var stopwatch = Stopwatch.StartNew();
        using (var input = File.OpenRead(sourceFile))
        using (var output = File.Create(outPath))
        {
            compressor.Compress(input, output);
        }

        stopwatch.Stop();

        bool roundTripOk = VerifyRoundTrip(compressor, sourceFile, outPath);
        if (!roundTripOk)
        {
            Log.Warning("[{Algorithm}] Проверка распаковки не прошла: данные не совпадают с оригиналом", compressor.Name);
        }

        var result = new CompressionResult(
            compressor.Name,
            outPath,
            originalSize,
            FileValidator.GetSize(outPath),
            stopwatch.Elapsed,
            roundTripOk);

        Log.Information(
            "[{Algorithm}] {Original} -> {Compressed} байт ({Ratio:F2} %), {Ms:F1} мс, проверка: {Ok}",
            result.Algorithm,
            result.OriginalSize,
            result.CompressedSize,
            result.Ratio,
            result.Elapsed.TotalMilliseconds,
            result.RoundTripOk);

        return result;
    }

    private static bool VerifyRoundTrip(ICompressor compressor, string originalFile, string archiveFile)
    {
        string tmp = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            using (var input = File.OpenRead(archiveFile))
            using (var output = File.Create(tmp))
            {
                compressor.Decompress(input, output);
            }

            return Hash(originalFile).SequenceEqual(Hash(tmp));
        }
        finally
        {
            File.Delete(tmp);
        }
    }

    private static byte[] Hash(string path)
    {
        using var stream = File.OpenRead(path);
        return SHA256.HashData(stream);
    }
}
