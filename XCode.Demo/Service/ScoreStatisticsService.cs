using XCode.DataAccessLayer;
using XCode.Demo.Entity;

namespace XCode.Demo.Service;

public sealed class ScoreStatisticsService
{
    private readonly DAL _dal = DAL.Create("school");

    public IList<StudentCourseScoreStatistics> GetStudentCourseScores(
        long? studentId = null,
        long? teacherId = null,
        long? courseId = null)
    {
        var conditions = new List<string>();
        if (studentId.HasValue) conditions.Add($"s.id = {studentId.Value}");
        if (teacherId.HasValue) conditions.Add($"t.id = {teacherId.Value}");
        if (courseId.HasValue) conditions.Add($"c.id = {courseId.Value}");

        var whereClause = conditions.Count == 0
            ? "1 = 1"
            : string.Join(" AND ", conditions);

        var sql = $"""
            SELECT
                s.id AS StudentId,
                s.student_no AS StudentNo,
                s.student_name AS StudentName,
                t.id AS TeacherId,
                t.teacher_no AS TeacherNo,
                t.teacher_name AS TeacherName,
                c.id AS CourseId,
                c.course_no AS CourseNo,
                c.course_name AS CourseName,
                sc.score AS Score
            FROM score sc
            INNER JOIN student s ON s.id = sc.student_id
            INNER JOIN course c ON c.id = sc.course_id
            INNER JOIN teacher t ON t.id = c.teacher_id
            WHERE {whereClause}
            ORDER BY s.id, c.id
            """;

        return _dal.Query<StudentCourseScoreStatistics>(sql, null).ToList();
    }
}
