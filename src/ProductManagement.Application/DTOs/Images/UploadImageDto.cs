namespace ProductManagement.Application.DTOs.Images;

public record UploadImageDto(
    Stream Content,
    string FileName,
    string ContentType,
    long Length
);