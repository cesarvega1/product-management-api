using ProductManagement.Domain.Entities;
using Xunit;

namespace ProductManagement.UnitTests.Domain.Entities;

public class ProductTests
{
    [Fact]
  
    public void Constructor_ShouldCreateProduct_WhenDataIsValid()
    {
        // Arrange
        string name = "Mouse";
        string description = "Wireless mouse";
        decimal price = 50000m;
        int stock = 10;

        // Act
        var product = new Product(
            name,
            description,
            price,
            stock
        );

        // Assert
        Assert.Equal(name, product.Name);
        Assert.Equal(description, product.Description);
        Assert.Equal(price, product.Price);
        Assert.Equal(stock, product.Stock);
        Assert.True(product.IsActive);
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Null(product.Image);
        Assert.Equal(product.CreatedAt, product.UpdatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
 
    public void Constructor_ShouldThrowException_WhenNameIsInvalid(
        string? name)
    {
        // Arrange
        string description = "Wireless mouse";
        decimal price = 50000m;
        int stock = 10;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Product(name!, description, price, stock)
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1000)]
    [InlineData(-50000)]
  
    public void Constructor_ShouldThrowException_WhenPriceIsInvalid(
        decimal price)
    {
        // Arrange
        string name = "Mouse";
        string description = "Wireless mouse";
        int stock = 10;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Product(name, description, price, stock)
        );
    }
    [Theory]
    [InlineData(-1)]
    [InlineData(-10)]
    [InlineData(-100)]
  
    public void Constructor_ShouldThrowException_WhenStockIsNegative(
        int stock)
    {
        // Arrange
        string name = "Mouse";
        string description = "Wireless mouse";
        decimal price = 50000m;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Product(name, description, price, stock)
        );
    }
    
    [Fact]
   
    public void Constructor_ShouldCreateProduct_WhenStockIsZero()
    {
        // Arrange
        string name = "Mouse";
        string description = "Wireless mouse";
        decimal price = 50000m;
        int stock = 0;

        // Act
        var product = new Product(
            name,
            description,
            price,
            stock
        );

        // Assert
        Assert.Equal(0, product.Stock);
    }
    [Fact]
 
    public void Update_ShouldModifyProduct_WhenDataIsValid()
    {
        // Arrange
        var product = new Product(
            "Mouse",
            "Wireless mouse",
            50000m,
            10
        );

        // Act
        product.Update(
            "Gaming Mouse",
            "RGB mouse",
            85000m,
            20
        );

        // Assert
        Assert.Equal("Gaming Mouse", product.Name);
        Assert.Equal("RGB mouse", product.Description);
        Assert.Equal(85000m, product.Price);
        Assert.Equal(20, product.Stock);
    }
    [Fact]
 
    public void Update_ShouldPreserveIdAndCreatedAt()
    {
        // Arrange
        var product = new Product(
            "Mouse",
            "Wireless mouse",
            50000m,
            10
        );

        var originalId = product.Id;
        var originalCreatedAt = product.CreatedAt;

        // Act
        product.Update(
            "Gaming Mouse",
            "RGB mouse",
            85000m,
            20
        );

        // Assert
        Assert.Equal(originalId, product.Id);
        Assert.Equal(originalCreatedAt, product.CreatedAt);
    }
    
    [Fact]
  
    public void Update_ShouldRefreshUpdatedAt()
    {
        // Arrange
        var product = new Product(
            "Mouse",
            "Wireless mouse",
            50000m,
            10
        );

        var beforeUpdate = DateTime.UtcNow;

        // Act
        product.Update(
            "Gaming Mouse",
            "RGB mouse",
            85000m,
            20
        );

        var afterUpdate = DateTime.UtcNow;

        // Assert
        Assert.InRange(
            product.UpdatedAt,
            beforeUpdate,
            afterUpdate
        );
    }
    
    [Fact]
  
    public void Update_ShouldPreserveState_WhenPriceIsInvalid()
    {
        // Arrange
        var product = new Product(
            "Mouse",
            "Wireless mouse",
            50000m,
            10
        );

        var originalUpdatedAt = product.UpdatedAt;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            product.Update(
                "Gaming Mouse",
                "RGB mouse",
                -85000m,
                20
            )
        );

        Assert.Equal("Mouse", product.Name);
        Assert.Equal("Wireless mouse", product.Description);
        Assert.Equal(50000m, product.Price);
        Assert.Equal(10, product.Stock);
        Assert.Equal(originalUpdatedAt, product.UpdatedAt);
    }
    
    [Fact]
  
    
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var product = new Product(
            "Mouse",
            "Wireless mouse",
            50000m,
            10
        );

        // Act
        product.Deactivate();

        // Assert
        Assert.False(product.IsActive);
    }
    
    [Fact]
   
    
    public void Activate_ShouldSetIsActiveToTrue()
    {
        // Arrange
        var product = new Product(
            "Mouse",
            "Wireless mouse",
            50000m,
            10
        );

        product.Deactivate();

        // Act
        product.Activate();

        // Assert
        Assert.True(product.IsActive);
    }
    [Fact]
   
    
    public void SetImage_ShouldAssignImageReference()
    {
        // Arrange
        var product = new Product(
            "Mouse",
            "Wireless mouse",
            50000m,
            10
        );

        string image = "products/mouse.jpg";

        // Act
        product.SetImage(image);

        // Assert
        Assert.Equal(image, product.Image);
    }
    [Fact]
   
    
    public void SetImage_ShouldReplaceExistingImage()
    {
        // Arrange
        var product = new Product(
            "Mouse",
            "Wireless mouse",
            50000m,
            10
        );

        product.SetImage("products/old-mouse.jpg");

        // Act
        product.SetImage("products/new-mouse.png");

        // Assert
        Assert.Equal(
            "products/new-mouse.png",
            product.Image
        );
    }
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
   
    
    public void SetImage_ShouldThrowException_WhenImageIsInvalid(
        string? image)
    {
        // Arrange
        var product = new Product(
            "Mouse",
            "Wireless mouse",
            50000m,
            10
        );

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            product.SetImage(image!)
        );

        Assert.Null(product.Image);
    }
    [Fact]
    
    
    public void RemoveImage_ShouldSetImageToNull()
    {
        // Arrange
        var product = new Product(
            "Mouse",
            "Wireless mouse",
            50000m,
            10
        );

        product.SetImage("products/mouse.jpg");

        // Act
        product.RemoveImage();

        // Assert
        Assert.Null(product.Image);
    }
    
}