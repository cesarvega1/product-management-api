namespace ProductManagement.Application.DTOs.Images;

public record ImageResponseDto(
    Stream Content,
    string ContentType,
    string FileName
);