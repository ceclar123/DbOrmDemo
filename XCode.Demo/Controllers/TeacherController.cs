using Microsoft.AspNetCore.Mvc;
using XCode.Demo.Models;
using XCode.Demo.Service;

namespace XCode.Demo.Controllers;

[ApiController]
[Route("api/teacher")]
public sealed class TeacherController(TeacherService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<TeacherDto>> GetAll() =>
        Ok(service.GetAll().Select(TeacherDto.From));

    [HttpGet("{id:long}")]
    public ActionResult<TeacherDto> Get(long id)
    {
        var teacher = service.GetById(id);
        return teacher is null ? NotFound() : TeacherDto.From(teacher);
    }

    [HttpPost]
    public ActionResult<TeacherDto> Create(CreateTeacherRequest request)
    {
        var teacher = service.Create(request.TeacherNo, request.TeacherName, request.Title);
        return CreatedAtAction(nameof(Get), new { id = teacher.ID }, TeacherDto.From(teacher));
    }

    [HttpPut("{id:long}")]
    public ActionResult<TeacherDto> Update(long id, UpdateTeacherRequest request)
    {
        var teacher = service.GetById(id);
        if (teacher is null) return NotFound();

        service.Update(teacher, request.TeacherName, request.Title);
        return TeacherDto.From(teacher);
    }

    [HttpDelete("{id:long}")]
    public IActionResult Delete(long id)
    {
        var teacher = service.GetById(id);
        if (teacher is null) return NotFound();

        service.Delete(teacher);
        return NoContent();
    }
}
