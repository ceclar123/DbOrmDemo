using NUnit.Framework;
using XCode.Demo.Service;

namespace XCode.Demo.Tests;

[TestFixture]
public sealed class ScoreStatisticsServiceTests
{
    private readonly ScoreStatisticsService _service = new();

    [Test]
    public void GetStudentCourseScores_ShouldReturnStudentCourseAndScoreFields()
    {
        var results = _service.GetStudentCourseScores();

        Assert.That(results, Is.Not.Null);
        Assert.That(results, Is.Not.Empty, "数据库中没有成绩数据，无法验证学生课程成绩查询结果。");

        var first = results[0];

        Assert.Multiple(() =>
        {
            Assert.That(first.StudentId, Is.GreaterThan(0));
            Assert.That(first.StudentNo, Is.Not.Empty);
            Assert.That(first.StudentName, Is.Not.Empty);
            Assert.That(first.CourseId, Is.GreaterThan(0));
            Assert.That(first.CourseNo, Is.Not.Empty);
            Assert.That(first.CourseName, Is.Not.Empty);
            Assert.That(first.Score, Is.Not.Null);
        });
    }
}
