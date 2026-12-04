
using ProductManagement.Application.DTOs.Images;
using ProductManagement.Application.Exceptions;

namespace ProductManagement.Application.Validators;

public static class ImageValidator
{
    private const long MaxFileSize = 5 * 1024 * 1024;

    private static readonly Dictionary<string, string>
        AllowedFormats = new(StringComparer.OrdinalIgnoreCase)
        {
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg" },
            { ".png", "image/png" },
            { ".webp", "image/webp" }
        };

    public static async Task ValidateAsync(
        UploadImageDto dto,
        CancellationToken cancellationToken = default)
    {
        if (!dto.Content.CanRead || !dto.Content.CanSeek)
        {
            throw new InvalidImageException(
                "The image stream is invalid.");
        }

        var actualLength = dto.Content.Length;

        if (actualLength <= 0)
        {
            throw new InvalidImageException(
                "The image cannot be empty.");
        }

        if (actualLength > MaxFileSize)
        {
            throw new InvalidImageException(
                "The image cannot exceed 5 MB.");
        }

        if (dto.Length != actualLength)
        {
            throw new InvalidImageException(
                "The declared image size is invalid.");
        }

        var extension = Path.GetExtension(dto.FileName);

        if (!AllowedFormats.TryGetValue(
                extension, out var expectedContentType))
        {
            throw new InvalidImageException(
                "Only JPG, PNG and WebP images are allowed.");
        }

        if (!string.Equals(
                dto.ContentType,
                expectedContentType,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidImageException(
                "The image content type is invalid.");
        }

        var header = new byte[12];

        dto.Content.Position = 0;

        try
        {
            var bytesRead = await dto.Content.ReadAtLeastAsync(
                header,
                header.Length,
                false,
                cancellationToken
            );

            if (!HasValidSignature(
                    header,
                    bytesRead,
                    expectedContentType))
            {
                throw new InvalidImageException(
                    "The file signature does not match the image format.");
            }
        }
        finally
        {
            dto.Content.Position = 0;
        }
    }

    private static bool HasValidSignature(
        byte[] header,
        int bytesRead,
        string contentType)
    {
        return contentType switch
        {
            "image/jpeg" =>
                bytesRead >= 3 &&
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF,

            "image/png" =>
                bytesRead >= 8 &&
                header[0] == 0x89 &&
                header[1] == 0x50 &&
                header[2] == 0x4E &&
                header[3] == 0x47 &&
                header[4] == 0x0D &&
                header[5] == 0x0A &&
                header[6] == 0x1A &&
                header[7] == 0x0A,

            "image/webp" =>
                bytesRead >= 12 &&
                header[0] == 0x52 &&
                header[1] == 0x49 &&
                header[2] == 0x46 &&
                header[3] == 0x46 &&
                header[8] == 0x57 &&
                header[9] == 0x45 &&
                header[10] == 0x42 &&
                header[11] == 0x50,

            _ => false
        };
    }
}
