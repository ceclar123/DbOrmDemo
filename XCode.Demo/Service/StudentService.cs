using XCode.Demo.Entity;
using XCode.DataAccessLayer;

namespace XCode.Demo.Service;

public sealed class StudentService
{
    public IList<Student> GetAll()
    {
        return Student.FindAll();
    }

    public Student? GetById(long id)
    {
        return Student.FindByKey(id);
    }

    public Student Create(string studentNo, string studentName, string gender, DateTime? birthday, string className)
    {
        var now = DateTime.Now;
        var student = new Student
        {
            GmtCreate = now,
            GmtModified = now,
            StudentNo = studentNo,
            StudentName = studentName,
            Gender = gender,
            Birthday = birthday,
            ClassName = className
        };

        student.Insert();
        return student;
    }

    public void Update(Student student, string studentName, string gender, DateTime? birthday, string className)
    {
        student.StudentName = studentName;
        student.Gender = gender;
        student.Birthday = birthday;
        student.ClassName = className;
        student.GmtModified = DateTime.Now;
        student.Update();
    }

    public void Delete(Student student)
    {
        student.Delete();
    }

    public bool DeleteById(long studentId)
    {
        var dal = DAL.Create("school");
        dal.BeginTransaction();

        try
        {
            var student = Student.FindByKey(studentId); 
            if (student is null)
            {
                dal.Rollback();
                return false;
            }

            dal.Execute("DELETE FROM score WHERE student_id = @studentId", new { studentId });
            student.Delete();
            dal.Commit();
            return true;
        }
        catch
        {
            dal.Rollback();
            throw;
        }
    }
}
