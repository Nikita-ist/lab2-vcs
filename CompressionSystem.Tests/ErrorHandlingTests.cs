using CompressionSystem;
using Xunit;

namespace CompressionSystem.Tests;

/// <summary>Тесты обработки исключений и проверки аргументов (ЛР №5).</summary>
public class ErrorHandlingTests
{
    [Fact]
    public void Compress_Should_Throw_ArgumentNullException_For_Null_Input()
    {
        var compressor = new ZipCompressor();

        Assert.Throws<ArgumentNullException>(() => compressor.Compress(null!, new MemoryStream()));
    }

    [Fact]
    public void Zip_Decompress_Should_Wrap_Invalid_Data_Into_CompressionException()
    {
        var compressor = new ZipCompressor();
        using var garbage = new MemoryStream(new byte[] { 1, 2, 3 });

        Assert.Throws<CompressionException>(() => compressor.Decompress(garbage, new MemoryStream()));
    }

    [Fact]
    public void Lzma_Decompress_Should_Wrap_Truncated_Data_Into_CompressionException()
    {
        var compressor = new LzmaCompressor();
        using var truncated = new MemoryStream(new byte[] { 1, 2, 3 });

        Assert.Throws<CompressionException>(() => compressor.Decompress(truncated, new MemoryStream()));
    }

    [Fact]
    public void FileValidator_Exists_Should_Return_False_For_Missing_File()
    {
        Assert.False(FileValidator.Exists(Path.Combine(Path.GetTempPath(), "no_such_file_" + Guid.NewGuid().ToString("N"))));
    }

    [Fact]
    public void FileValidator_GetSize_Should_Throw_For_Missing_File()
    {
        Assert.Throws<FileNotFoundException>(() =>
            FileValidator.GetSize(Path.Combine(Path.GetTempPath(), "no_such_file_" + Guid.NewGuid().ToString("N"))));
    }

    [Fact]
    public void ArchiveManager_Should_Throw_For_Blank_Source_Path()
    {
        var manager = new ArchiveManager(new[] { new MockCompressor() });

        Assert.ThrowsAny<ArgumentException>(() => manager.CompressAll(" ", "out"));
    }
}
