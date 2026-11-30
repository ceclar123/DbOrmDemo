using System.ComponentModel;
using NewLife;
using XCode;
using XCode.DataAccessLayer;

namespace XCode.Demo.Entity;

[Serializable]
[DataObject]
[BindTable("course", Description = "课程表", ConnName = "school")]
public partial class Course : Entity<Course>
{
    private long _id;
    private DateTime _gmtCreate;
    private DateTime _gmtModified;
    private string _courseNo = "";
    private string _courseName = "";
    private long? _teacherId;
    private decimal _credit;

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

    [DisplayName("课程编号")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("course_no", "课程编号", "varchar")]
    public string CourseNo { get => _courseNo; set { if (_courseNo != value) { _courseNo = value; OnPropertyChanged(nameof(CourseNo)); } } }

    [DisplayName("课程名称")]
    [DataObjectField(false, false, true, 100)]
    [BindColumn("course_name", "课程名称", "varchar")]
    public string CourseName { get => _courseName; set { if (_courseName != value) { _courseName = value; OnPropertyChanged(nameof(CourseName)); } } }

    [DisplayName("任课教师ID")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("teacher_id", "任课教师ID", "bigint", Precision = 20)]
    public long? TeacherID { get => _teacherId; set { if (_teacherId != value) { _teacherId = value; OnPropertyChanged(nameof(TeacherID)); } } }

    [DisplayName("学分")]
    [DataObjectField(false, false, true, 4)]
    [BindColumn("credit", "学分", "decimal", Precision = 4, Scale = 1)]
    public decimal Credit { get => _credit; set { if (_credit != value) { _credit = value; OnPropertyChanged(nameof(Credit)); } } }

    public override object? this[string name]
    {
        get => name switch
        {
            nameof(ID) => _id,
            nameof(GmtCreate) => _gmtCreate,
            nameof(GmtModified) => _gmtModified,
            nameof(CourseNo) => _courseNo,
            nameof(CourseName) => _courseName,
            nameof(TeacherID) => _teacherId,
            nameof(Credit) => _credit,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case nameof(ID): _id = value.ToLong(); break;
                case nameof(GmtCreate): _gmtCreate = value.ToDateTime(); break;
                case nameof(GmtModified): _gmtModified = value.ToDateTime(); break;
                case nameof(CourseNo): _courseNo = value as string ?? ""; break;
                case nameof(CourseName): _courseName = value as string ?? ""; break;
                case nameof(TeacherID): _teacherId = value is null or DBNull ? null : value.ToLong(); break;
                case nameof(Credit): _credit = value.ToDecimal(); break;
                default: base[name] = value; break;
            }
        }
    }
}
