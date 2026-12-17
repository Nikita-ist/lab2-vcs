using Serilog;

namespace CompressionSystem;

/// <summary>
/// Базовый класс компрессоров: проверка аргументов, логирование и обработка исключений
/// находятся в одном месте, а наследники реализуют только сам алгоритм.
/// </summary>
public abstract class CompressorBase : ICompressor
{
    /// <inheritdoc />
    public abstract string Name { get; }

    /// <inheritdoc />
    public abstract string Extension { get; }

    /// <inheritdoc />
    public void Compress(Stream input, Stream output)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        Log.Information("[{Algorithm}] Сжатие началось", Name);
        Log.Debug("[{Algorithm}] Размер входного потока: {Length}", Name, input.CanSeek ? input.Length : -1);

        try
        {
            CompressCore(input, output);
            Log.Debug("[{Algorithm}] Сжатие завершено без ошибок", Name);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or NotSupportedException)
        {
            throw CreateFailure("сжатия", ex);
        }
    }

    /// <inheritdoc />
    public void Decompress(Stream input, Stream output)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        Log.Information("[{Algorithm}] Распаковка началась", Name);

        try
        {
            DecompressCore(input, output);
            Log.Debug("[{Algorithm}] Распаковка завершена без ошибок", Name);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or NotSupportedException)
        {
            throw CreateFailure("распаковки", ex);
        }
    }

    /// <summary>Реализация алгоритма сжатия.</summary>
    /// <param name="input">Поток с исходными данными.</param>
    /// <param name="output">Поток для записи сжатых данных.</param>
    protected abstract void CompressCore(Stream input, Stream output);

    /// <summary>Реализация алгоритма распаковки.</summary>
    /// <param name="input">Поток со сжатыми данными.</param>
    /// <param name="output">Поток для записи распакованных данных.</param>
    protected abstract void DecompressCore(Stream input, Stream output);

    private CompressionException CreateFailure(string operation, Exception inner)
    {
        Log.Error(inner, "[{Algorithm}] Ошибка {Operation}", Name, operation);
        return new CompressionException($"[{Name}] Ошибка {operation}: {inner.Message}", inner);
    }
}
