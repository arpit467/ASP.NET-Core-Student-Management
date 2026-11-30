namespace StudentManagementApi.Exceptions;

/// <summary>
/// Exception thrown when an operation conflicts with existing resource state (e.g., duplicate unique key).
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
