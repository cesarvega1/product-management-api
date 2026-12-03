namespace ProductManagement.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public int Stock { get; private set; }

    public string? Image { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    public Product(
        string name,
        string description,
        decimal price,
        int stock)
    {
        ValidateName(name);
        ValidatePrice(price);
        ValidateStock(stock);
        
        
        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description;
        Price = price;
        Stock = stock;
        
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void Update(
        string name,
        string description,
        decimal price,
        int stock)
    {
        ValidateName(name);
        ValidatePrice(price);
        ValidateStock(stock);
        
        Name = name.Trim();
        Description = description;
        Price = price;
        Stock = stock;

        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetImage(string image)
    {
        if (string.IsNullOrWhiteSpace(image))
        {
            throw new ArgumentException("Se requiere una referencia de imagen del producto", nameof(image));
        }
        Image = image;
        UpdatedAt = DateTime.UtcNow;
    }


    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Nombre del producto es requerido", nameof(name));
        }
    }

    public void RemoveImage()
    {
        Image = null;
        UpdatedAt = DateTime.UtcNow;
    }


    private static void ValidatePrice(decimal price)
    {
        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "El precio del producto debe ser mayor que zero ");
        }
    }

    private static void ValidateStock(int stock)
    {
        if (stock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stock),"El stock de productos no puede ser negativo");
        }
    }
}