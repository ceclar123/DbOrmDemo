namespace XCode.Demo.Entity;

public sealed class StudentCourseScoreStatistics
{
    public long StudentId { get; set; }

    public string StudentNo { get; set; } = "";

    public string StudentName { get; set; } = "";

    public long? TeacherId { get; set; }

    public string TeacherNo { get; set; } = "";

    public string TeacherName { get; set; } = "";

    public long CourseId { get; set; }

    public string CourseNo { get; set; } = "";

    public string CourseName { get; set; } = "";

    public decimal? Score { get; set; }
}
