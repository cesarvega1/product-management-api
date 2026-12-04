using ProductManagement.Application.DTOs.Products;
using ProductManagement.Application.DTOs.Images;

namespace ProductManagement.Application.Interfaces.Services;

public interface IProductService
{
    Task<ProductResponseDto> CreateAsync(
        CreateProductDto dto,
        CancellationToken cancellationToken = default);

    Task<ProductResponseDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<ProductResponseDto> UpdateAsync(
        Guid id,
        UpdateProductDto dto,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ProductResponseDto> ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ProductResponseDto> DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ProductResponseDto> UploadImageAsync(
        Guid id,
        UploadImageDto dto,
        CancellationToken cancellationToken = default);

    Task<ImageResponseDto> GetImageAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ProductResponseDto> DeleteImageAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}