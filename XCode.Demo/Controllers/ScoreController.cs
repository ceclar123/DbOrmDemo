using Microsoft.AspNetCore.Mvc;
using XCode.Demo.Entity;
using XCode.Demo.Models;
using XCode.Demo.Service;

namespace XCode.Demo.Controllers;

[ApiController]
[Route("api/score")]
public sealed class ScoreController(ScoreService service, ScoreStatisticsService statistics) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<ScoreDto>> GetAll() =>
        Ok(service.GetAll().Select(ScoreDto.From));

    [HttpGet("{id:long}")]
    public ActionResult<ScoreDto> Get(long id)
    {
        var score = service.GetById(id);
        return score is null ? NotFound() : ScoreDto.From(score);
    }

    /// <summary>按学生、教师、课程筛选的成绩统计（三表联查）。</summary>
    [HttpGet("statistics")]
    public ActionResult<IEnumerable<StudentCourseScoreStatistics>> GetStatistics(
        [FromQuery] long? studentId, [FromQuery] long? teacherId, [FromQuery] long? courseId) =>
        Ok(statistics.GetStudentCourseScores(studentId, teacherId, courseId));

    [HttpPost]
    public ActionResult<ScoreDto> Create(CreateScoreRequest request)
    {
        var score = service.Create(request.StudentId, request.CourseId, request.ScoreValue, request.ExamDate?.Date);
        return CreatedAtAction(nameof(Get), new { id = score.ID }, ScoreDto.From(score));
    }

    [HttpPut("{id:long}")]
    public ActionResult<ScoreDto> Update(long id, UpdateScoreRequest request)
    {
        var score = service.GetById(id);
        if (score is null) return NotFound();

        service.Update(score, request.ScoreValue, request.ExamDate?.Date);
        return ScoreDto.From(score);
    }

    [HttpDelete("{id:long}")]
    public IActionResult Delete(long id)
    {
        var score = service.GetById(id);
        if (score is null) return NotFound();

        service.Delete(score);
        return NoContent();
    }
}
