using System.ComponentModel;
using NewLife;
using XCode;
using XCode.DataAccessLayer;

namespace XCode.Demo.Entity;

[Serializable]
[DataObject]
[BindTable("teacher", Description = "教师表", ConnName = "school")]
public partial class Teacher : Entity<Teacher>
{
    private long _id;
    private DateTime _gmtCreate;
    private DateTime _gmtModified;
    private string _teacherNo = "";
    private string _teacherName = "";
    private string _title = "";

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

    [DisplayName("工号")]
    [DataObjectField(false, false, true, 20)]
    [BindColumn("teacher_no", "工号", "varchar")]
    public string TeacherNo { get => _teacherNo; set { if (_teacherNo != value) { _teacherNo = value; OnPropertyChanged(nameof(TeacherNo)); } } }

    [DisplayName("姓名")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("teacher_name", "姓名", "varchar")]
    public string TeacherName { get => _teacherName; set { if (_teacherName != value) { _teacherName = value; OnPropertyChanged(nameof(TeacherName)); } } }

    [DisplayName("职称")]
    [DataObjectField(false, false, true, 50)]
    [BindColumn("title", "职称", "varchar")]
    public string Title { get => _title; set { if (_title != value) { _title = value; OnPropertyChanged(nameof(Title)); } } }

    public override object? this[string name]
    {
        get => name switch
        {
            nameof(ID) => _id,
            nameof(GmtCreate) => _gmtCreate,
            nameof(GmtModified) => _gmtModified,
            nameof(TeacherNo) => _teacherNo,
            nameof(TeacherName) => _teacherName,
            nameof(Title) => _title,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case nameof(ID): _id = value.ToLong(); break;
                case nameof(GmtCreate): _gmtCreate = value.ToDateTime(); break;
                case nameof(GmtModified): _gmtModified = value.ToDateTime(); break;
                case nameof(TeacherNo): _teacherNo = value as string ?? ""; break;
                case nameof(TeacherName): _teacherName = value as string ?? ""; break;
                case nameof(Title): _title = value as string ?? ""; break;
                default: base[name] = value; break;
            }
        }
    }
}
