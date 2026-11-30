using System.ComponentModel;
using NewLife;
using XCode;
using XCode.DataAccessLayer;

namespace XCode.Demo.Entity;

[Serializable]
[DataObject]
[BindTable("score", Description = "成绩表", ConnName = "school")]
public partial class Score : Entity<Score>
{
    private long _id;
    private DateTime _gmtCreate;
    private DateTime _gmtModified;
    private long _studentId;
    private long _courseId;
    private decimal? _score;
    private DateTime? _examDate;

    [DisplayName("主键")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("id", "主键", "bigint", Precision = 20)]
    public long ID { get => _id; set { if (_id != value) { _id = value; OnPropertyChanged(nameof(ID)); } } }

    [DisplayName("创建时间")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("gmt_create", "创建时间", "datetime")]
    public DateTime GmtCreate { get => _gmtCreate; set { if (_gmtCreate != value) { _gmtCreate = value; OnPropertyChanged(nameof(GmtCreate)); } } }

    [DisplayName("修改时间")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("gmt_modified", "修改时间", "datetime")]
    public DateTime GmtModified { get => _gmtModified; set { if (_gmtModified != value) { _gmtModified = value; OnPropertyChanged(nameof(GmtModified)); } } }

    [DisplayName("学生ID")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("student_id", "学生ID", "bigint", Precision = 20)]
    public long StudentID { get => _studentId; set { if (_studentId != value) { _studentId = value; OnPropertyChanged(nameof(StudentID)); } } }

    [DisplayName("课程ID")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("course_id", "课程ID", "bigint", Precision = 20)]
    public long CourseID { get => _courseId; set { if (_courseId != value) { _courseId = value; OnPropertyChanged(nameof(CourseID)); } } }

    [DisplayName("成绩")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("score", "成绩", "decimal", Precision = 5, Scale = 2)]
    public decimal? ScoreValue { get => _score; set { if (_score != value) { _score = value; OnPropertyChanged(nameof(ScoreValue)); } } }

    [DisplayName("考试日期")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("exam_date", "考试日期", "date")]
    public DateTime? ExamDate { get => _examDate; set { if (_examDate != value) { _examDate = value; OnPropertyChanged(nameof(ExamDate)); } } }

    public override object? this[string name]
    {
        get => name switch
        {
            nameof(ID) => _id,
            nameof(GmtCreate) => _gmtCreate,
            nameof(GmtModified) => _gmtModified,
            nameof(StudentID) => _studentId,
            nameof(CourseID) => _courseId,
            nameof(ScoreValue) => _score,
            nameof(ExamDate) => _examDate,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case nameof(ID): _id = value.ToLong(); break;
                case nameof(GmtCreate): _gmtCreate = value.ToDateTime(); break;
                case nameof(GmtModified): _gmtModified = value.ToDateTime(); break;
                case nameof(StudentID): _studentId = value.ToLong(); break;
                case nameof(CourseID): _courseId = value.ToLong(); break;
                case nameof(ScoreValue): _score = value is null or DBNull ? null : value.ToDecimal(); break;
                case nameof(ExamDate): _examDate = value is null or DBNull ? null : value.ToDateTime(); break;
                default: base[name] = value; break;
            }
        }
    }
}
