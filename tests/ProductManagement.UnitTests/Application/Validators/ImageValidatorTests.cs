
using Xunit;
using ProductManagement.Application.DTOs.Images;
using ProductManagement.Application.Exceptions;
using ProductManagement.Application.Validators;

namespace ProductManagement.UnitTests.Application.Validators;

public class ImageValidatorTests
{
    private const int MaxFileSize = 5 * 1024 * 1024;

    // Firmas binarias de los formatos permitidos
    private static readonly byte[] JpegSignature =
    {
        0xFF, 0xD8, 0xFF
    };

    private static readonly byte[] PngSignature =
    {
        0x89, 0x50, 0x4E, 0x47,
        0x0D, 0x0A, 0x1A, 0x0A
    };

    private static readonly byte[] WebpSignature =
    {
        0x52, 0x49, 0x46, 0x46,
        0x00, 0x00, 0x00, 0x00,
        0x57, 0x45, 0x42, 0x50
    };

    [Theory]
    [InlineData("mouse.jpg", "image/jpeg")]
    [InlineData("mouse.jpeg", "image/jpeg")]
    [InlineData("mouse.png", "image/png")]
    [InlineData("mouse.webp", "image/webp")]
    public async Task ValidateAsync_ShouldAcceptImage_WhenFormatIsValid(
        string fileName,
        string contentType)
    {
        // Arrange
        byte[] signature = contentType switch
        {
            "image/jpeg" => JpegSignature,
            "image/png" => PngSignature,
            "image/webp" => WebpSignature,
            _ => throw new ArgumentException("Invalid format")
        };

        using var stream = new MemoryStream(signature);

        var dto = new UploadImageDto(
            stream,
            fileName,
            contentType,
            stream.Length
        );

        // Act
        var exception = await Record.ExceptionAsync(
            () => ImageValidator.ValidateAsync(dto)
        );

        // Assert
        Assert.Null(exception);
        Assert.Equal(0L, stream.Position);
    }

    [Fact]
    public async Task ValidateAsync_ShouldAcceptImage_WhenSizeIsExactlyFiveMb()
    {
        // Arrange
        var bytes = new byte[MaxFileSize];

        Array.Copy(
            JpegSignature,
            bytes,
            JpegSignature.Length
        );

        using var stream = new MemoryStream(bytes);

        var dto = new UploadImageDto(
            stream,
            "mouse.jpg",
            "image/jpeg",
            stream.Length
        );

        // Act
        var exception = await Record.ExceptionAsync(
            () => ImageValidator.ValidateAsync(dto)
        );

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public async Task ValidateAsync_ShouldRejectImage_WhenSizeExceedsFiveMb()
    {
        // Arrange
        using var stream = new MemoryStream(
            new byte[MaxFileSize + 1]
        );

        var dto = new UploadImageDto(
            stream,
            "mouse.jpg",
            "image/jpeg",
            stream.Length
        );

        // Act & Assert
        await Assert.ThrowsAsync<InvalidImageException>(
            () => ImageValidator.ValidateAsync(dto)
        );
    }

    [Fact]
    public async Task ValidateAsync_ShouldRejectImage_WhenFileIsEmpty()
    {
        // Arrange
        using var stream = new MemoryStream();

        var dto = new UploadImageDto(
            stream,
            "mouse.jpg",
            "image/jpeg",
            stream.Length
        );

        // Act & Assert
        await Assert.ThrowsAsync<InvalidImageException>(
            () => ImageValidator.ValidateAsync(dto)
        );
    }

    [Theory]
    [InlineData("document.pdf")]
    [InlineData("program.exe")]
    [InlineData("animation.gif")]
    [InlineData("image")]
    public async Task ValidateAsync_ShouldRejectImage_WhenExtensionIsInvalid(
        string fileName)
    {
        // Arrange
        using var stream = new MemoryStream(JpegSignature);

        var dto = new UploadImageDto(
            stream,
            fileName,
            "image/jpeg",
            stream.Length
        );

        // Act & Assert
        await Assert.ThrowsAsync<InvalidImageException>(
            () => ImageValidator.ValidateAsync(dto)
        );
    }

    [Fact]
    public async Task ValidateAsync_ShouldRejectImage_WhenContentTypeIsInvalid()
    {
        // Arrange
        using var stream = new MemoryStream(JpegSignature);

        var dto = new UploadImageDto(
            stream,
            "mouse.jpg",
            "image/png",
            stream.Length
        );

        // Act & Assert
        await Assert.ThrowsAsync<InvalidImageException>(
            () => ImageValidator.ValidateAsync(dto)
        );
    }

    [Fact]
    public async Task ValidateAsync_ShouldRejectImage_WhenDeclaredSizeIsIncorrect()
    {
        // Arrange
        using var stream = new MemoryStream(JpegSignature);

        var dto = new UploadImageDto(
            stream,
            "mouse.jpg",
            "image/jpeg",
            stream.Length + 100
        );

        // Act & Assert
        await Assert.ThrowsAsync<InvalidImageException>(
            () => ImageValidator.ValidateAsync(dto)
        );
    }

    [Theory]
    [InlineData("mouse.jpg", "image/jpeg")]
    [InlineData("mouse.png", "image/png")]
    [InlineData("mouse.webp", "image/webp")]
    public async Task ValidateAsync_ShouldRejectImage_WhenSignatureIsInvalid(
        string fileName,
        string contentType)
    {
        // Arrange
        using var stream = new MemoryStream(new byte[12]);

        var dto = new UploadImageDto(
            stream,
            fileName,
            contentType,
            stream.Length
        );

        // Act & Assert
        await Assert.ThrowsAsync<InvalidImageException>(
            () => ImageValidator.ValidateAsync(dto)
        );

        Assert.Equal(0L, stream.Position);
    }

    [Fact]
    public async Task ValidateAsync_ShouldResetStreamPosition()
    {
        // Arrange
        using var stream = new MemoryStream(JpegSignature);

        stream.Position = 2;

        var dto = new UploadImageDto(
            stream,
            "mouse.jpg",
            "image/jpeg",
            stream.Length
        );

        // Act
        await ImageValidator.ValidateAsync(dto);

        // Assert
        Assert.Equal(0L, stream.Position);
    }
    
    
}
