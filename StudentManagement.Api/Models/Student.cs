namespace StudentManagement.Api.Models;

public sealed record Student(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    DateOnly DateOfBirth,
    string Course);
