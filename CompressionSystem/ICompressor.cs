namespace CompressionSystem;

/// <summary>
/// Абстракция (центр "звезды" сетевой структуры из ЛР №1).
/// ArchiveManager знает ТОЛЬКО про этот интерфейс.
/// </summary>
public interface ICompressor
{
    /// <summary>Название алгоритма сжатия.</summary>
    string Name { get; }

    /// <summary>Расширение файла архива вместе с точкой (например, ".zip").</summary>
    string Extension { get; }

    /// <summary>Сжимает данные из входного потока в выходной.</summary>
    /// <param name="input">Поток с исходными данными.</param>
    /// <param name="output">Поток для записи сжатых данных.</param>
    void Compress(Stream input, Stream output);

    /// <summary>Распаковывает данные из входного потока в выходной.</summary>
    /// <param name="input">Поток со сжатыми данными.</param>
    /// <param name="output">Поток для записи распакованных данных.</param>
    void Decompress(Stream input, Stream output);
}
