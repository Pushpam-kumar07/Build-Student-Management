using StudentManagement.Api.Models;

namespace StudentManagement.Api.Services;

public interface IStudentService
{
    IReadOnlyList<Student> GetAll();

    Student? GetById(Guid id);

    Student Create(Student student);

    Student? Update(Guid id, Student student);

    bool Delete(Guid id);
}
