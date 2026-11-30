using Microsoft.AspNetCore.Mvc;
using XCode.Demo.Models;
using XCode.Demo.Service;

namespace XCode.Demo.Controllers;

[ApiController]
[Route("api/course")]
public sealed class CourseController(CourseService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<CourseDto>> GetAll() =>
        Ok(service.GetAll().Select(CourseDto.From));

    [HttpGet("{id:long}")]
    public ActionResult<CourseDto> Get(long id)
    {
        var course = service.GetById(id);
        return course is null ? NotFound() : CourseDto.From(course);
    }

    [HttpPost]
    public ActionResult<CourseDto> Create(CreateCourseRequest request)
    {
        var course = service.Create(request.CourseNo, request.CourseName, request.TeacherId, request.Credit);
        return CreatedAtAction(nameof(Get), new { id = course.ID }, CourseDto.From(course));
    }

    [HttpPut("{id:long}")]
    public ActionResult<CourseDto> Update(long id, UpdateCourseRequest request)
    {
        var course = service.GetById(id);
        if (course is null) return NotFound();

        service.Update(course, request.CourseName, request.TeacherId, request.Credit);
        return CourseDto.From(course);
    }

    [HttpDelete("{id:long}")]
    public IActionResult Delete(long id)
    {
        var course = service.GetById(id);
        if (course is null) return NotFound();

        service.Delete(course);
        return NoContent();
    }
}
