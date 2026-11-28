using StudentManagement.Api.Models;

namespace StudentManagement.Api.Services;

public sealed class StudentService : IStudentService
{
    private readonly Dictionary<Guid, Student> students = new();
    private readonly object syncRoot = new();

    public IReadOnlyList<Student> GetAll()
    {
        lock (syncRoot)
        {
            return students.Values
                .OrderBy(student => student.LastName)
                .ThenBy(student => student.FirstName)
                .ToArray();
        }
    }

    public Student? GetById(Guid id)
    {
        lock (syncRoot)
        {
            return students.GetValueOrDefault(id);
        }
    }

    public Student Create(Student student)
    {
        lock (syncRoot)
        {
            EnsureEmailIsUnique(student.Email, null);

            var createdStudent = student with { Id = Guid.NewGuid() };
            students.Add(createdStudent.Id, createdStudent);
            return createdStudent;
        }
    }

    public Student? Update(Guid id, Student student)
    {
        lock (syncRoot)
        {
            if (!students.ContainsKey(id))
            {
                return null;
            }

            EnsureEmailIsUnique(student.Email, id);

            var updatedStudent = student with { Id = id };
            students[id] = updatedStudent;
            return updatedStudent;
        }
    }

    public bool Delete(Guid id)
    {
        lock (syncRoot)
        {
            return students.Remove(id);
        }
    }

    private void EnsureEmailIsUnique(string email, Guid? excludedStudentId)
    {
        var duplicateExists = students.Values.Any(student =>
            student.Id != excludedStudentId &&
            string.Equals(student.Email, email, StringComparison.OrdinalIgnoreCase));

        if (duplicateExists)
        {
            throw new StudentEmailConflictException(email);
        }
    }
}
