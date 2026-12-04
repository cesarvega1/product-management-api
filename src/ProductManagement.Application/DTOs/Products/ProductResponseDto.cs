namespace ProductManagement.Application.DTOs.Products;

public record  ProductResponseDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    string? Image,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);