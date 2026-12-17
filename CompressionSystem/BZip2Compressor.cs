using ICSharpCode.SharpZipLib.BZip2;

namespace CompressionSystem;

/// <summary>Узел 3: BZIP2 (NuGet-пакет SharpZipLib).</summary>
public sealed class BZip2Compressor : CompressorBase
{
    private const int CompressionLevel = 9;

    /// <inheritdoc />
    public override string Name => "BZIP2";

    /// <inheritdoc />
    public override string Extension => ".bz2";

    /// <inheritdoc />
    protected override void CompressCore(Stream input, Stream output)
    {
        BZip2.Compress(input, output, false, CompressionLevel);
    }

    /// <inheritdoc />
    protected override void DecompressCore(Stream input, Stream output)
    {
        BZip2.Decompress(input, output, false);
    }
}
