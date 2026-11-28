using Microsoft.AspNetCore.Mvc;
using StudentManagement.Api.Contracts;
using StudentManagement.Api.Models;
using StudentManagement.Api.Services;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StudentsController : ControllerBase
{
    private readonly IStudentService studentService;

    public StudentsController(IStudentService studentService)
    {
        this.studentService = studentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Student>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Student>> GetAll()
    {
        return Ok(studentService.GetAll());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Student> GetById(Guid id)
    {
        var student = studentService.GetById(id);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Student), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Student> Create(CreateStudentRequest request)
    {
        try
        {
            var student = studentService.Create(ToStudent(request));
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }
        catch (StudentEmailConflictException exception)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Student email already exists.",
                Detail = exception.Message
            });
        }
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Student> Update(Guid id, UpdateStudentRequest request)
    {
        try
        {
            var student = studentService.Update(id, ToStudent(request));
            return student is null ? NotFound() : Ok(student);
        }
        catch (StudentEmailConflictException exception)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Student email already exists.",
                Detail = exception.Message
            });
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(Guid id)
    {
        return studentService.Delete(id) ? NoContent() : NotFound();
    }

    private static Student ToStudent(StudentRequest request)
    {
        return new Student(
            Guid.Empty,
            request.FirstName.Trim(),
            request.LastName.Trim(),
            request.Email.Trim(),
            request.DateOfBirth!.Value,
            request.Course.Trim());
    }
}
