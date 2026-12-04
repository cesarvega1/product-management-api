namespace ProductManagement.Application.Exceptions;

public class ImageNotFoundException : Exception
{
    public ImageNotFoundException(Guid productId)
        : base($"Product with ID '{productId}' does not have an image.")
    {
    }
}