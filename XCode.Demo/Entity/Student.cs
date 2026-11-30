using System.ComponentModel;
using NewLife;
using XCode;
using XCode.DataAccessLayer;

namespace XCode.Demo.Entity;

[Serializable]
[DataObject]
[BindTable("student", Description = "学生表", ConnName = "school")]
public partial class Student : Entity<Student>
{
    private long _id;
    private DateTime _gmtCreate;
    private DateTime _gmtModified;
    private string _studentNo = "";
    private string _studentName = "";
    private string _gender = "";
    private DateTime? _birthday;
    private string _className = "";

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

    [DisplayName("学号")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("student_no", "学号", "varchar")]
    public string StudentNo { get => _studentNo; set { if (_studentNo != value) { _studentNo = value; OnPropertyChanged(nameof(StudentNo)); } } }

    [DisplayName("姓名")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("student_name", "姓名", "varchar")]
    public string StudentName { get => _studentName; set { if (_studentName != value) { _studentName = value; OnPropertyChanged(nameof(StudentName)); } } }

    [DisplayName("性别")]
    [DataObjectField(false, false, true, 1)]
    [BindColumn("gender", "性别", "char")]
    public string Gender { get => _gender; set { if (_gender != value) { _gender = value; OnPropertyChanged(nameof(Gender)); } } }

    [DisplayName("出生日期")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("birthday", "出生日期", "date")]
    public DateTime? Birthday { get => _birthday; set { if (_birthday != value) { _birthday = value; OnPropertyChanged(nameof(Birthday)); } } }

    [DisplayName("班级")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("class_name", "班级", "varchar")]
    public string ClassName { get => _className; set { if (_className != value) { _className = value; OnPropertyChanged(nameof(ClassName)); } } }

    public override object? this[string name]
    {
        get => name switch
        {
            nameof(ID) => _id,
            nameof(GmtCreate) => _gmtCreate,
            nameof(GmtModified) => _gmtModified,
            nameof(StudentNo) => _studentNo,
            nameof(StudentName) => _studentName,
            nameof(Gender) => _gender,
            nameof(Birthday) => _birthday,
            nameof(ClassName) => _className,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case nameof(ID): _id = value.ToLong(); break;
                case nameof(GmtCreate): _gmtCreate = value.ToDateTime(); break;
                case nameof(GmtModified): _gmtModified = value.ToDateTime(); break;
                case nameof(StudentNo): _studentNo = value as string ?? ""; break;
                case nameof(StudentName): _studentName = value as string ?? ""; break;
                case nameof(Gender): _gender = value as string ?? ""; break;
                case nameof(Birthday): _birthday = value is null or DBNull ? null : value.ToDateTime(); break;
                case nameof(ClassName): _className = value as string ?? ""; break;
                default: base[name] = value; break;
            }
        }
    }
}
