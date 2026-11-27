using XCode.Demo.Entity;

namespace XCode.Demo.Service;

public sealed class ScoreService
{
    public IList<Score> GetAll()
    {
        return Score.FindAll();
    }

    public Score? GetById(long id)
    {
        return Score.FindByKey(id);
    }

    public Score Create(long studentId, long courseId, decimal? scoreValue, DateTime? examDate)
    {
        var now = DateTime.Now;
        var score = new Score
        {
            GmtCreate = now,
            GmtModified = now,
            StudentID = studentId,
            CourseID = courseId,
            ScoreValue = scoreValue,
            ExamDate = examDate
        };

        score.Insert();
        return score;
    }

    public void Update(Score score, decimal? scoreValue, DateTime? examDate)
    {
        score.ScoreValue = scoreValue;
        score.ExamDate = examDate;
        score.GmtModified = DateTime.Now;
        score.Update();
    }

    public void Delete(Score score)
    {
        score.Delete();
    }
}
