using XCode.Demo.Entity;

namespace XCode.Demo.Service;

public sealed class CourseService
{
    public IList<Course> GetAll()
    {
        return Course.FindAll();
    }

    public Course? GetById(long id)
    {
        return Course.FindByKey(id);
    }

    public Course Create(string courseNo, string courseName, long? teacherId, decimal credit)
    {
        var now = DateTime.Now;
        var course = new Course
        {
            GmtCreate = now,
            GmtModified = now,
            CourseNo = courseNo,
            CourseName = courseName,
            TeacherID = teacherId,
            Credit = credit
        };

        course.Insert();
        return course;
    }

    public void Update(Course course, string courseName, long? teacherId, decimal credit)
    {
        course.CourseName = courseName;
        course.TeacherID = teacherId;
        course.Credit = credit;
        course.GmtModified = DateTime.Now;
        course.Update();
    }

    public void Delete(Course course)
    {
        course.Delete();
    }
}
