using System.ComponentModel.DataAnnotations;
using XCode.Demo.Entity;

namespace XCode.Demo.Models;

// Student
public sealed record StudentDto(long Id, string StudentNo, string StudentName, string Gender, DateTime? Birthday, string ClassName)
{
    public static StudentDto From(Student s) => new(s.ID, s.StudentNo, s.StudentName, s.Gender, s.Birthday, s.ClassName);
}

public sealed record CreateStudentRequest(
    [Required] string StudentNo,
    [Required] string StudentName,
    [Required] string Gender,
    DateTime? Birthday,
    [Required] string ClassName);

public sealed record UpdateStudentRequest(
    [Required] string StudentName,
    [Required] string Gender,
    DateTime? Birthday,
    [Required] string ClassName);

// Teacher
public sealed record TeacherDto(long Id, string TeacherNo, string TeacherName, string Title)
{
    public static TeacherDto From(Teacher t) => new(t.ID, t.TeacherNo, t.TeacherName, t.Title);
}

public sealed record CreateTeacherRequest([Required] string TeacherNo, [Required] string TeacherName, [Required] string Title);

public sealed record UpdateTeacherRequest([Required] string TeacherName, [Required] string Title);

// Course
public sealed record CourseDto(long Id, string CourseNo, string CourseName, long? TeacherId, decimal Credit)
{
    public static CourseDto From(Course c) => new(c.ID, c.CourseNo, c.CourseName, c.TeacherID, c.Credit);
}

public sealed record CreateCourseRequest([Required] string CourseNo, [Required] string CourseName, long? TeacherId, decimal Credit);

public sealed record UpdateCourseRequest([Required] string CourseName, long? TeacherId, decimal Credit);

// Score
public sealed record ScoreDto(long Id, long StudentId, long CourseId, decimal? ScoreValue, DateTime? ExamDate)
{
    public static ScoreDto From(Score s) => new(s.ID, s.StudentID, s.CourseID, s.ScoreValue, s.ExamDate);
}

public sealed record CreateScoreRequest(long StudentId, long CourseId, decimal? ScoreValue, DateTime? ExamDate);

public sealed record UpdateScoreRequest(decimal? ScoreValue, DateTime? ExamDate);
