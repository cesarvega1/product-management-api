namespace ProductManagement.Application.Exceptions;

public class PersistenceNotCommittedException : Exception
{
    public PersistenceNotCommittedException(
        string message,
        Exception? innerException = null)
        : base(message, innerException)
    {
    }
}