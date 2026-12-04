using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using ProductManagement.Application.DTOs.Images;
using ProductManagement.Application.DTOs.Products;
using ProductManagement.Application.Exceptions;
using ProductManagement.Application.Interfaces.Repositories;
using ProductManagement.Application.Interfaces.Services;
using ProductManagement.Application.Services;
using ProductManagement.Domain.Entities;

namespace ProductManagement.UnitTests.Application.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock = new();
    private readonly Mock<IImageStorageService> _imageStorageMock = new();
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        _productService = new ProductService(
            _repositoryMock.Object, _imageStorageMock.Object);
    }

    private static Product CreateProduct() =>
        new("Mouse", "Wireless mouse", 50000m, 10);

    private static MemoryStream CreateJpegStream() => new(new byte[]
    {
        0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10,
        0x4A, 0x46, 0x49, 0x46, 0x00, 0x01
    });

    private static UploadImageDto CreateImageDto(Stream stream) =>
        new(stream, "mouse.jpg", "image/jpeg", stream.Length);

    private void SetupProduct(Product product)
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(
            product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
    }

    private void SetupMissingProduct(Guid id)
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(
            id, It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);
    }

    private void SetupUpdate(Product product)
    {
        _repositoryMock.Setup(r => r.UpdateAsync(
            product, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
    }

    private void SetupUpload(UploadImageDto dto, string reference)
    {
        _imageStorageMock.Setup(s => s.UploadAsync(
            dto.Content, dto.FileName, dto.ContentType,
            It.IsAny<CancellationToken>())).ReturnsAsync(reference);
    }

    private void VerifyNoUpdate() => _repositoryMock.Verify(r => r.UpdateAsync(
        It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never());

    private void VerifyNoUpload() => _imageStorageMock.Verify(s => s.UploadAsync(
        It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(),
        It.IsAny<CancellationToken>()), Times.Never());

    private void VerifyNoImageDelete() => _imageStorageMock.Verify(s => s.DeleteAsync(
        It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never());

    private void SetupImageDelete(string reference) => _imageStorageMock.Setup(s => s.DeleteAsync(
        reference, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

    // Create
    [Fact]
    public async Task CreateAsync_ShouldCreateProduct_WhenDataIsValid()
    {
        var dto = new CreateProductDto("Mouse", "Wireless mouse", 50000m, 10);
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Product>(),
            It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await _productService.CreateAsync(dto);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(dto.Name, result.Name);
        Assert.Equal(dto.Description, result.Description);
        Assert.Equal(dto.Price, result.Price);
        Assert.Equal(dto.Stock, result.Stock);
        Assert.True(result.IsActive);
        Assert.Null(result.Image);
        _repositoryMock.Verify(r => r.AddAsync(It.Is<Product>(p =>
            p.Id == result.Id && p.Name == dto.Name && p.Description == dto.Description &&
            p.Price == dto.Price && p.Stock == dto.Stock),
            It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenPriceIsInvalid()
    {
        var dto = new CreateProductDto("Mouse", "Wireless mouse", -50000m, 10);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _productService.CreateAsync(dto));
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>(),
            It.IsAny<CancellationToken>()), Times.Never());
    }

    // Get by ID
    [Fact]
    public async Task GetByIdAsync_ShouldReturnProduct_WhenProductExists()
    {
        var product = CreateProduct();
        SetupProduct(product);

        var result = await _productService.GetByIdAsync(product.Id);

        Assert.Equal(product.Id, result.Id);
        Assert.Equal(product.Name, result.Name);
        Assert.Equal(product.Description, result.Description);
        Assert.Equal(product.Price, result.Price);
        Assert.Equal(product.Stock, result.Stock);
        _repositoryMock.Verify(r => r.GetByIdAsync(product.Id,
            It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowException_WhenProductDoesNotExist()
    {
        var id = Guid.NewGuid();
        SetupMissingProduct(id);
        await Assert.ThrowsAsync<ProductNotFoundException>(
            () => _productService.GetByIdAsync(id));
        _repositoryMock.Verify(r => r.GetByIdAsync(id,
            It.IsAny<CancellationToken>()), Times.Once());
    }

    // Get all
    [Fact]
    public async Task GetAllAsync_ShouldReturnProducts()
    {
        var products = new List<Product>
        {
            CreateProduct(),
            new("Keyboard", "Mechanical keyboard", 150000m, 5)
        };
        _repositoryMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var result = await _productService.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Mouse", result[0].Name);
        Assert.Equal("Keyboard", result[1].Name);
        _repositoryMock.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoProductsExist()
    {
        _repositoryMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product>());
        Assert.Empty(await _productService.GetAllAsync());
    }

    // Update
    [Fact]
    public async Task UpdateAsync_ShouldUpdateProduct_WhenDataIsValid()
    {
        var product = CreateProduct();
        var dto = new UpdateProductDto("Gaming Mouse", "RGB mouse", 85000m, 20);
        SetupProduct(product);
        SetupUpdate(product);

        var result = await _productService.UpdateAsync(product.Id, dto);

        Assert.Equal(product.Id, result.Id);
        Assert.Equal(dto.Name, result.Name);
        Assert.Equal(dto.Description, result.Description);
        Assert.Equal(dto.Price, result.Price);
        Assert.Equal(dto.Stock, result.Stock);
        _repositoryMock.Verify(r => r.UpdateAsync(It.Is<Product>(p =>
            p.Id == product.Id && p.Name == dto.Name && p.Description == dto.Description &&
            p.Price == dto.Price && p.Stock == dto.Stock),
            It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenProductDoesNotExist()
    {
        var id = Guid.NewGuid();
        var dto = new UpdateProductDto("Gaming Mouse", "RGB mouse", 85000m, 20);
        SetupMissingProduct(id);
        await Assert.ThrowsAsync<ProductNotFoundException>(
            () => _productService.UpdateAsync(id, dto));
        VerifyNoUpdate();
    }

    [Fact]
    public async Task UpdateAsync_ShouldNotSaveProduct_WhenDataIsInvalid()
    {
        var product = CreateProduct();
        var dto = new UpdateProductDto("Gaming Mouse", "RGB mouse", -85000m, 20);
        SetupProduct(product);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _productService.UpdateAsync(product.Id, dto));
        Assert.Equal("Mouse", product.Name);
        Assert.Equal(50000m, product.Price);
        VerifyNoUpdate();
    }

    // Delete product
    [Fact]
    public async Task DeleteAsync_ShouldDeleteProduct_WhenProductHasNoImage()
    {
        var product = CreateProduct();
        SetupProduct(product);
        _repositoryMock.Setup(r => r.DeleteAsync(product, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        await _productService.DeleteAsync(product.Id);
        _repositoryMock.Verify(r => r.DeleteAsync(product, It.IsAny<CancellationToken>()), Times.Once());
        VerifyNoImageDelete();
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteProductAndImage_WhenImageExists()
    {
        var product = CreateProduct();
        const string reference = "products/mouse.jpg";
        product.SetImage(reference);
        SetupProduct(product);
        _repositoryMock.Setup(r => r.DeleteAsync(product, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        SetupImageDelete(reference);
        await _productService.DeleteAsync(product.Id);
        _repositoryMock.Verify(r => r.DeleteAsync(product, It.IsAny<CancellationToken>()), Times.Once());
        _imageStorageMock.Verify(s => s.DeleteAsync(reference, It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrowException_WhenProductDoesNotExist()
    {
        var id = Guid.NewGuid();
        SetupMissingProduct(id);
        await Assert.ThrowsAsync<ProductNotFoundException>(() => _productService.DeleteAsync(id));
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Product>(),
            It.IsAny<CancellationToken>()), Times.Never());
        VerifyNoImageDelete();
    }

    // Status
    [Fact]
    public async Task ActivateAsync_ShouldActivateProduct()
    {
        var product = CreateProduct();
        product.Deactivate();
        SetupProduct(product);
        SetupUpdate(product);
        var result = await _productService.ActivateAsync(product.Id);
        Assert.True(result.IsActive);
        _repositoryMock.Verify(r => r.UpdateAsync(It.Is<Product>(p =>
            p.Id == product.Id && p.IsActive), It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task DeactivateAsync_ShouldDeactivateProduct()
    {
        var product = CreateProduct();
        SetupProduct(product);
        SetupUpdate(product);
        var result = await _productService.DeactivateAsync(product.Id);
        Assert.False(result.IsActive);
        _repositoryMock.Verify(r => r.UpdateAsync(It.Is<Product>(p =>
            p.Id == product.Id && !p.IsActive), It.IsAny<CancellationToken>()), Times.Once());
    }

    // Upload and replace image
    [Fact]
    public async Task UploadImageAsync_ShouldUploadImage_WhenImageIsValid()
    {
        var product = CreateProduct();
        using var stream = CreateJpegStream();
        var dto = CreateImageDto(stream);
        const string reference = "products/mouse.jpg";
        SetupProduct(product);
        SetupUpload(dto, reference);
        SetupUpdate(product);

        var result = await _productService.UploadImageAsync(product.Id, dto);

        Assert.Equal(reference, result.Image);
        _imageStorageMock.Verify(s => s.UploadAsync(stream, dto.FileName, dto.ContentType,
            It.IsAny<CancellationToken>()), Times.Once());
        _repositoryMock.Verify(r => r.UpdateAsync(It.Is<Product>(p => p.Image == reference),
            It.IsAny<CancellationToken>()), Times.Once());
        VerifyNoImageDelete();
    }

    [Fact]
    public async Task UploadImageAsync_ShouldReplaceExistingImage()
    {
        var product = CreateProduct();
        const string previousImage = "products/old-mouse.jpg";
        const string newImage = "products/new-mouse.jpg";
        product.SetImage(previousImage);
        using var stream = CreateJpegStream();
        var dto = new UploadImageDto(stream, "new-mouse.jpg", "image/jpeg", stream.Length);
        SetupProduct(product);
        SetupUpload(dto, newImage);
        SetupUpdate(product);
        SetupImageDelete(previousImage);

        var result = await _productService.UploadImageAsync(product.Id, dto);

        Assert.Equal(newImage, result.Image);
        _imageStorageMock.Verify(s => s.DeleteAsync(previousImage, It.IsAny<CancellationToken>()), Times.Once());
        _repositoryMock.Verify(r => r.UpdateAsync(It.Is<Product>(p => p.Image == newImage),
            It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task UploadImageAsync_ShouldThrowException_WhenImageIsInvalid()
    {
        var product = CreateProduct();
        using var stream = new MemoryStream(new byte[] { 0x01, 0x02, 0x03 });
        var dto = new UploadImageDto(stream, "fake-image.jpg", "image/jpeg", stream.Length);
        SetupProduct(product);
        await Assert.ThrowsAsync<InvalidImageException>(() => _productService.UploadImageAsync(product.Id, dto));
        Assert.Null(product.Image);
        VerifyNoUpload();
        VerifyNoUpdate();
    }

    // Download image
    [Fact]
    public async Task GetImageAsync_ShouldReturnImage_WhenImageExists()
    {
        var product = CreateProduct();
        const string reference = "products/mouse.jpg";
        product.SetImage(reference);
        using var stream = CreateJpegStream();
        SetupProduct(product);
        _imageStorageMock.Setup(s => s.DownloadAsync(reference, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stream);

        var result = await _productService.GetImageAsync(product.Id);

        Assert.Equal("image/jpeg", result.ContentType);
        Assert.Equal("mouse.jpg", result.FileName);
        Assert.Same(stream, result.Content);
        _imageStorageMock.Verify(s => s.DownloadAsync(reference, It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task GetImageAsync_ShouldThrowException_WhenImageDoesNotExist()
    {
        var product = CreateProduct();
        SetupProduct(product);
        await Assert.ThrowsAsync<ImageNotFoundException>(() => _productService.GetImageAsync(product.Id));
        _imageStorageMock.Verify(s => s.DownloadAsync(It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never());
    }

    // Delete image
    [Fact]
    public async Task DeleteImageAsync_ShouldDeleteImage_WhenImageExists()
    {
        var product = CreateProduct();
        const string reference = "products/mouse.jpg";
        product.SetImage(reference);
        SetupProduct(product);
        SetupUpdate(product);
        SetupImageDelete(reference);

        var result = await _productService.DeleteImageAsync(product.Id);

        Assert.Null(result.Image);
        Assert.Equal(product.Id, result.Id);
        _repositoryMock.Verify(r => r.UpdateAsync(It.Is<Product>(p => p.Image == null),
            It.IsAny<CancellationToken>()), Times.Once());
        _imageStorageMock.Verify(s => s.DeleteAsync(reference, It.IsAny<CancellationToken>()), Times.Once());
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Product>(),
            It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task DeleteImageAsync_ShouldThrowException_WhenImageDoesNotExist()
    {
        var product = CreateProduct();
        SetupProduct(product);
        await Assert.ThrowsAsync<ImageNotFoundException>(() => _productService.DeleteImageAsync(product.Id));
        VerifyNoImageDelete();
        VerifyNoUpdate();
    }

    // Dependency failures and compensation
    [Fact]
    public async Task UploadImageAsync_ShouldPreserveProduct_WhenStorageFails()
    {
        var product = CreateProduct();
        const string previousImage = "products/old-mouse.jpg";
        product.SetImage(previousImage);
        var originalUpdatedAt = product.UpdatedAt;
        using var stream = CreateJpegStream();
        var dto = CreateImageDto(stream);
        SetupProduct(product);
        _imageStorageMock.Setup(s => s.UploadAsync(It.IsAny<Stream>(),
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new IOException("Storage service unavailable"));

        await Assert.ThrowsAsync<IOException>(() => _productService.UploadImageAsync(product.Id, dto));

        Assert.Equal(previousImage, product.Image);
        Assert.Equal(originalUpdatedAt, product.UpdatedAt);
        VerifyNoUpdate();
        VerifyNoImageDelete();
    }

    [Fact]
    public async Task DeleteAsync_ShouldNotDeleteImage_WhenRepositoryFails()
    {
        var product = CreateProduct();
        product.SetImage("products/mouse.jpg");
        SetupProduct(product);
        _repositoryMock.Setup(r => r.DeleteAsync(product, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Database unavailable"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => _productService.DeleteAsync(product.Id));
        VerifyNoImageDelete();
    }

    [Fact]
    public async Task UploadImageAsync_ShouldCompensate_WhenRepositoryFails()
    {
        var product = CreateProduct();
        const string previousImage = "products/old-mouse.jpg";
        const string newImage = "products/new-mouse.jpg";
        product.SetImage(previousImage);
        using var stream = CreateJpegStream();
        var dto = new UploadImageDto(stream, "new-mouse.jpg", "image/jpeg", stream.Length);
        SetupProduct(product);
        SetupUpload(dto, newImage);
        _repositoryMock.Setup(r => r.UpdateAsync(product, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new PersistenceNotCommittedException("Database update was not committed"));
        SetupImageDelete(newImage);

        await Assert.ThrowsAsync<PersistenceNotCommittedException>(
            () => _productService.UploadImageAsync(product.Id, dto));

        Assert.Equal(previousImage, product.Image);
        _imageStorageMock.Verify(s => s.DeleteAsync(newImage, CancellationToken.None), Times.Once());
        _imageStorageMock.Verify(s => s.DeleteAsync(previousImage,
            It.IsAny<CancellationToken>()), Times.Never());
    }
}
