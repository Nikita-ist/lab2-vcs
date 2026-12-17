using System.IO.Compression;

namespace CompressionSystem;

/// <summary>Узел 2: GZIP (встроенный System.IO.Compression).</summary>
public sealed class GZipCompressor : CompressorBase
{
    /// <inheritdoc />
    public override string Name => "GZIP";

    /// <inheritdoc />
    public override string Extension => ".gz";

    /// <inheritdoc />
    protected override void CompressCore(Stream input, Stream output)
    {
        using var gzip = new GZipStream(output, CompressionLevel.Optimal, leaveOpen: true);
        input.CopyTo(gzip);
    }

    /// <inheritdoc />
    protected override void DecompressCore(Stream input, Stream output)
    {
        using var gzip = new GZipStream(input, CompressionMode.Decompress, leaveOpen: true);
        gzip.CopyTo(output);
    }
}
