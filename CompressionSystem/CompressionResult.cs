namespace CompressionSystem;

/// <summary>Результат работы одного алгоритма.</summary>
/// <param name="Algorithm">Название алгоритма.</param>
/// <param name="OutputPath">Путь к созданному архиву.</param>
/// <param name="OriginalSize">Размер исходного файла в байтах.</param>
/// <param name="CompressedSize">Размер архива в байтах.</param>
/// <param name="Elapsed">Время сжатия.</param>
/// <param name="RoundTripOk">Признак успешной проверки "сжатие - распаковка".</param>
public record CompressionResult(
    string Algorithm,
    string OutputPath,
    long OriginalSize,
    long CompressedSize,
    TimeSpan Elapsed,
    bool RoundTripOk)
{
    /// <summary>Размер архива в процентах от исходного размера.</summary>
    public double Ratio => OriginalSize == 0 ? 0 : (double)CompressedSize / OriginalSize * 100.0;
}
