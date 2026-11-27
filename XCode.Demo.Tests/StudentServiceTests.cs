using NUnit.Framework;
using XCode.Demo.Entity;
using XCode.Demo.Service;

namespace XCode.Demo.Tests;

[TestFixture]
public sealed class StudentServiceTests
{
    private readonly StudentService _service = new();

    [Test]
    public void Create_ShouldPersistStudentWithProvidedValues()
    {
        var studentNo = CreateUniqueValue("NUnitStudent");
        Student? student = null;

        try
        {
            student = _service.Create(studentNo, "NUnit 测试学生", "男", new DateTime(2001, 2, 3), "测试班");

            Assert.That(student.ID, Is.GreaterThan(0));
            Assert.That(student.StudentNo, Is.EqualTo(studentNo));
            Assert.That(student.StudentName, Is.EqualTo("NUnit 测试学生"));
            Assert.That(student.Gender, Is.EqualTo("男"));
            Assert.That(student.Birthday, Is.EqualTo(new DateTime(2001, 2, 3)));
            Assert.That(student.ClassName, Is.EqualTo("测试班"));
            Assert.That(student.GmtCreate, Is.Not.EqualTo(default(DateTime)));
            Assert.That(student.GmtModified, Is.Not.EqualTo(default(DateTime)));
        }
        finally
        {
            student?.Delete();
        }
    }

    [Test]
    public void GetById_ShouldReturnPersistedStudent()
    {
        var studentNo = CreateUniqueValue("NUnitLookup");
        Student? created = null;

        try
        {
            created = _service.Create(studentNo, "待查询学生", "女", null, "查询班");

            var result = _service.GetById(created.ID);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ID, Is.EqualTo(created.ID));
            Assert.That(result.StudentNo, Is.EqualTo(studentNo));
        }
        finally
        {
            created?.Delete();
        }
    }

    [Test]
    public void Update_ShouldPersistChangedValues()
    {
        var studentNo = CreateUniqueValue("NUnitUpdate");
        Student? student = null;

        try
        {
            student = _service.Create(studentNo, "更新前", "男", null, "一班");
            var originalModified = student.GmtModified;

            _service.Update(student, "更新后", "女", new DateTime(2002, 3, 4), "二班");
            var result = _service.GetById(student.ID);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.StudentName, Is.EqualTo("更新后"));
            Assert.That(result.Gender, Is.EqualTo("女"));
            Assert.That(result.Birthday, Is.EqualTo(new DateTime(2002, 3, 4)));
            Assert.That(result.ClassName, Is.EqualTo("二班"));
            Assert.That(result.GmtModified, Is.GreaterThanOrEqualTo(originalModified));
        }
        finally
        {
            student?.Delete();
        }
    }

    [Test]
    public void Delete_ShouldRemoveStudent()
    {
        var studentNo = CreateUniqueValue("NUnitDelete");
        var student = _service.Create(studentNo, "待删除", "男", null, "删除班");

        _service.Delete(student);

        Assert.That(_service.GetById(student.ID), Is.Null);
    }

    private static string CreateUniqueValue(string prefix) => $"{prefix}_{Guid.NewGuid():N}"[..20];
}
