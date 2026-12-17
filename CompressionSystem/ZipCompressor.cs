using System.IO.Compression;

namespace CompressionSystem;

/// <summary>Узел 1: ZIP (встроенный System.IO.Compression).</summary>
public sealed class ZipCompressor : CompressorBase
{
    private const string EntryName = "data";

    /// <inheritdoc />
    public override string Name => "ZIP";

    /// <inheritdoc />
    public override string Extension => ".zip";

    /// <inheritdoc />
    protected override void CompressCore(Stream input, Stream output)
    {
        using var zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true);
        var entry = zip.CreateEntry(EntryName, CompressionLevel.Optimal);
        using var entryStream = entry.Open();
        input.CopyTo(entryStream);
    }

    /// <inheritdoc />
    protected override void DecompressCore(Stream input, Stream output)
    {
        using var zip = new ZipArchive(input, ZipArchiveMode.Read, leaveOpen: true);
        if (zip.Entries.Count == 0)
        {
            throw new InvalidDataException("ZIP-архив не содержит записей");
        }

        using var entryStream = zip.Entries[0].Open();
        entryStream.CopyTo(output);
    }
}
