using System.Text.Json;
using Microsoft.Extensions.Configuration;
using XCode.Demo.Entity;
using XCode.Demo.Service;
using XCode;
using XCode.DataAccessLayer;
using NewLife.Log;

namespace XCode.Demo;

internal static class Program
{
    private static readonly StudentService _studentService = new();

    private static void Main(string[] args)
    {
        try
        {
            Run();
        }
        finally
        {

        }
    }

    private static void Run()
    {
        var connectionString = Environment.GetEnvironmentVariable("SCHOOL_DB_CONNECTION") ?? ReadConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.WriteLine("请在 appsettings.json 的 ConnectionStrings:School 中配置 MySQL 连接字符串。");
            return;
        }

        DAL.AddConnStr("school", connectionString, null, "mysql");
        DAL dal = DAL.Create("school");

        while (true)
        {
            Console.WriteLine("\n1. 查询全部  2. 新增  3. 修改  4. 删除  0. 退出");
            Console.Write("请选择：");
            switch (Console.ReadLine())
            {
                case "1": ListStudents(); break;
                case "2": AddStudent(); break;
                case "3": UpdateStudent(); break;
                case "4": DeleteStudent(); break;
                case "0": return;
                default: Console.WriteLine("无效选项。"); break;
            }
        }
    }

    private static string? ReadConnectionString()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(filePath)) return null;

        using var document = JsonDocument.Parse(File.ReadAllText(filePath));
        return document.RootElement
            .GetProperty("ConnectionStrings")
            .GetProperty("School")
            .GetString();
    }

    private static void ListStudents()
    {
        foreach (var student in _studentService.GetAll())
        {
            Console.WriteLine($"{student.ID}: {student.StudentNo}, {student.StudentName}, {student.Gender}, {student.Birthday:yyyy-MM-dd}, {student.ClassName}");
        }
    }

    private static void AddStudent()
    {
        var student = _studentService.Create(
            ReadRequired("学号"),
            ReadRequired("姓名"),
            ReadRequired("性别"),
            ReadDate("出生日期，可留空"),
            ReadRequired("班级"));
        Console.WriteLine($"新增成功，ID={student.ID}。");
    }

    private static void UpdateStudent()
    {
        var student = FindStudent();
        if (student is null) return;

        _studentService.Update(
            student,
            ReadRequired("姓名"),
            ReadRequired("性别"),
            ReadDate("出生日期，可留空"),
            ReadRequired("班级"));
        Console.WriteLine("修改成功。");
    }

    private static void DeleteStudent()
    {
        var student = FindStudent();
        if (student is null) return;

        _studentService.Delete(student);
        Console.WriteLine("删除成功。");
    }

    private static Student? FindStudent()
    {
        Console.Write("请输入 ID：");
        if (!Int64.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("ID 格式不正确。");
            return null;
        }

        var student = _studentService.GetById(id);
        if (student is null) Console.WriteLine("未找到学生。");
        return student;
    }

    private static string ReadRequired(string name)
    {
        Console.Write($"请输入{name}：");
        return Console.ReadLine() ?? "";
    }

    private static DateTime? ReadDate(string name)
    {
        Console.Write($"请输入{name}：");
        return DateTime.TryParse(Console.ReadLine(), out var value) ? value.Date : null;
    }
}