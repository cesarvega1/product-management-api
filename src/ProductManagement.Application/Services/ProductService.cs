
using ProductManagement.Application.DTOs.Products;
using ProductManagement.Application.DTOs.Images;
using ProductManagement.Application.Exceptions;
using ProductManagement.Application.Interfaces.Repositories;
using ProductManagement.Application.Interfaces.Services;
using ProductManagement.Application.Mappings;
using ProductManagement.Application.Validators;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IImageStorageService _imageStorageService;

    public ProductService(
        IProductRepository productRepository,
        IImageStorageService imageStorageService)
    {
        _productRepository = productRepository;
        _imageStorageService = imageStorageService;
    }

    // Crear producto
    public async Task<ProductResponseDto> CreateAsync(
        CreateProductDto dto,
        CancellationToken cancellationToken = default)
    {
        var product = new Product(
            dto.Name,
            dto.Description,
            dto.Price,
            dto.Stock
        );

        await _productRepository.AddAsync(
            product, cancellationToken);

        return product.ToResponseDto();
    }

    // Consultar producto por ID
    public async Task<ProductResponseDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductOrThrowAsync(
            id, cancellationToken);

        return product.ToResponseDto();
    }

    // Listar productos
    public async Task<IReadOnlyList<ProductResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.GetAllAsync(
            cancellationToken);

        return products
            .Select(product => product.ToResponseDto())
            .ToList();
    }

    // Actualizar producto
    public async Task<ProductResponseDto> UpdateAsync(
        Guid id,
        UpdateProductDto dto,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductOrThrowAsync(
            id, cancellationToken);

        product.Update(
            dto.Name,
            dto.Description,
            dto.Price,
            dto.Stock
        );

        await _productRepository.UpdateAsync(
            product, cancellationToken);

        return product.ToResponseDto();
    }

    // Eliminar producto
    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductOrThrowAsync(
            id, cancellationToken);

        var imageReference = product.Image;

        await _productRepository.DeleteAsync(
            product, cancellationToken);

        if (!string.IsNullOrWhiteSpace(imageReference))
        {
            await _imageStorageService.DeleteAsync(
                imageReference, cancellationToken);
        }
    }

    // Activar producto
    public async Task<ProductResponseDto> ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductOrThrowAsync(
            id, cancellationToken);

        product.Activate();

        await _productRepository.UpdateAsync(
            product, cancellationToken);

        return product.ToResponseDto();
    }

    // Desactivar producto
    public async Task<ProductResponseDto> DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductOrThrowAsync(
            id, cancellationToken);

        product.Deactivate();

        await _productRepository.UpdateAsync(
            product, cancellationToken);

        return product.ToResponseDto();
    }

    // Subir o reemplazar imagen
    public async Task<ProductResponseDto> UploadImageAsync(
        Guid id,
        UploadImageDto dto,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductOrThrowAsync(
            id, cancellationToken);

        await ImageValidator.ValidateAsync(
            dto, cancellationToken);

        var previousImage = product.Image;

        var newImage = await _imageStorageService.UploadAsync(
            dto.Content,
            dto.FileName,
            dto.ContentType,
            cancellationToken
        );

        try
        {
            product.SetImage(newImage);

            await _productRepository.UpdateAsync(
                product, cancellationToken);
        }
        catch (PersistenceNotCommittedException persistenceException)
        {
            // Restaurar la referencia anterior
            if (string.IsNullOrWhiteSpace(previousImage))
            {
                product.RemoveImage();
            }
            else
            {
                product.SetImage(previousImage);
            }

            // Compensar eliminando la nueva imagen
            if (newImage != previousImage)
            {
                try
                {
                    await _imageStorageService.DeleteAsync(
                        newImage,
                        CancellationToken.None
                    );
                }
                catch (Exception cleanupException)
                {
                    throw new AggregateException(
                        "Persistence and image cleanup failed.",
                        persistenceException,
                        cleanupException
                    );
                }
            }

            throw;
        }

        // Eliminar la imagen anterior
        if (!string.IsNullOrWhiteSpace(previousImage)
            && previousImage != newImage)
        {
            await _imageStorageService.DeleteAsync(
                previousImage, cancellationToken);
        }

        return product.ToResponseDto();
    }

    // Consultar imagen
    public async Task<ImageResponseDto> GetImageAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductOrThrowAsync(
            id, cancellationToken);

        var imageReference = product.Image;

        if (string.IsNullOrWhiteSpace(imageReference))
        {
            throw new ImageNotFoundException(id);
        }

        var contentType = GetImageContentType(imageReference);
        var fileName = Path.GetFileName(imageReference);

        var stream = await _imageStorageService.DownloadAsync(
            imageReference, cancellationToken);

        return new ImageResponseDto(
            stream,
            contentType,
            fileName
        );
    }

    // Eliminar imagen
    public async Task<ProductResponseDto> DeleteImageAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductOrThrowAsync(
            id, cancellationToken);

        var imageReference = product.Image;

        if (string.IsNullOrWhiteSpace(imageReference))
        {
            throw new ImageNotFoundException(id);
        }

        product.RemoveImage();

        await _productRepository.UpdateAsync(
            product, cancellationToken);

        await _imageStorageService.DeleteAsync(
            imageReference, cancellationToken);

        return product.ToResponseDto();
    }

    // Buscar producto o lanzar excepción
    private async Task<Product> GetProductOrThrowAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(
            id, cancellationToken);

        return product ?? throw new ProductNotFoundException(id);
    }

    // Obtener tipo MIME
    private static string GetImageContentType(
        string imageReference)
    {
        var extension = Path.GetExtension(imageReference)
            .ToLowerInvariant();

        return extension switch
        {
            ".jpg" => "image/jpeg",
            ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };
    }
}
