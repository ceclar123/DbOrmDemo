using XCode.DataAccessLayer;
using XCode.Demo.Service;

namespace XCode.Demo;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = Environment.GetEnvironmentVariable("SCHOOL_DB_CONNECTION")
            ?? builder.Configuration.GetConnectionString("School");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("请在 appsettings.json 的 ConnectionStrings:School 或环境变量 SCHOOL_DB_CONNECTION 中配置 MySQL 连接字符串。");

        DAL.AddConnStr("school", connectionString, null, "mysql");

        builder.Services.AddControllers();
        builder.Services.AddSingleton<StudentService>();
        builder.Services.AddSingleton<TeacherService>();
        builder.Services.AddSingleton<CourseService>();
        builder.Services.AddSingleton<ScoreService>();
        builder.Services.AddSingleton<ScoreStatisticsService>();

        var app = builder.Build();

        app.MapControllers();
        app.Run();
    }
}
