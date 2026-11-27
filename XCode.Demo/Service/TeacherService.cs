using XCode.Demo.Entity;

namespace XCode.Demo.Service;

public sealed class TeacherService
{
    public IList<Teacher> GetAll()
    {
        return Teacher.FindAll();
    }

    public Teacher? GetById(long id)
    {
        return Teacher.FindByKey(id);
    }

    public Teacher Create(string teacherNo, string teacherName, string title)
    {
        var now = DateTime.Now;
        var teacher = new Teacher
        {
            GmtCreate = now,
            GmtModified = now,
            TeacherNo = teacherNo,
            TeacherName = teacherName,
            Title = title
        };

        teacher.Insert();
        return teacher;
    }

    public void Update(Teacher teacher, string teacherName, string title)
    {
        teacher.TeacherName = teacherName;
        teacher.Title = title;
        teacher.GmtModified = DateTime.Now;
        teacher.Update();
    }

    public void Delete(Teacher teacher)
    {
        teacher.Delete();
    }
}
