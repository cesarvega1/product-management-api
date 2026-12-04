using ProductManagement.Application.DTOs.Products;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Mappings;

public static class ProductMapper
{
    public static ProductResponseDto ToResponseDto(
        this Product product)
    {
        return new ProductResponseDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.Image,
            product.IsActive,
            product.CreatedAt,
            product.UpdatedAt
        );
    }
}