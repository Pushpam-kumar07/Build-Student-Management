namespace StudentManagement.Api.Services;

public sealed class StudentEmailConflictException : Exception
{
    public StudentEmailConflictException(string email)
        : base($"A student with email '{email}' already exists.")
    {
    }
}
