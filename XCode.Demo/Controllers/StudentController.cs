using Microsoft.AspNetCore.Mvc;
using XCode.Demo.Models;
using XCode.Demo.Service;

namespace XCode.Demo.Controllers;

[ApiController]
[Route("api/student")]
public sealed class StudentController(StudentService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<StudentDto>> GetAll() =>
        Ok(service.GetAll().Select(StudentDto.From));

    [HttpGet("{id:long}")]
    public ActionResult<StudentDto> Get(long id)
    {
        var student = service.GetById(id);
        return student is null ? NotFound() : StudentDto.From(student);
    }

    [HttpPost]
    public ActionResult<StudentDto> Create(CreateStudentRequest request)
    {
        var student = service.Create(request.StudentNo, request.StudentName, request.Gender, request.Birthday?.Date, request.ClassName);
        return CreatedAtAction(nameof(Get), new { id = student.ID }, StudentDto.From(student));
    }

    [HttpPut("{id:long}")]
    public ActionResult<StudentDto> Update(long id, UpdateStudentRequest request)
    {
        var student = service.GetById(id);
        if (student is null) return NotFound();

        service.Update(student, request.StudentName, request.Gender, request.Birthday?.Date, request.ClassName);
        return StudentDto.From(student);
    }

    /// <summary>删除学生，并同时删除其成绩。</summary>
    [HttpDelete("{id:long}")]
    public IActionResult Delete(long id) =>
        service.DeleteById(id) ? NoContent() : NotFound();
}
