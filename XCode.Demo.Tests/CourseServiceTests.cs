using NUnit.Framework;
using XCode.Demo.Entity;
using XCode.Demo.Service;

namespace XCode.Demo.Tests;

[TestFixture]
public sealed class CourseServiceTests
{
    private readonly CourseService _service = new();

    [Test]
    public void CreateAndGetById_ShouldPersistCourse()
    {
        var courseNo = $"N{Guid.NewGuid():N}"[..20];
        Course? course = null;

        try
        {
            course = _service.Create(courseNo, "NUnit 测试课程", null, 3.5m);

            var result = _service.GetById(course.ID);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.CourseNo, Is.EqualTo(courseNo));
            Assert.That(result.CourseName, Is.EqualTo("NUnit 测试课程"));
            Assert.That(result.TeacherID, Is.Null);
            Assert.That(result.Credit, Is.EqualTo(3.5m));
        }
        finally
        {
            course?.Delete();
        }
    }
}
