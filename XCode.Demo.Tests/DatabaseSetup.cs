using NUnit.Framework;
using System.Text.Json;
using XCode.DataAccessLayer;

namespace XCode.Demo.Tests;

[SetUpFixture]
public sealed class DatabaseSetup
{
    [OneTimeSetUp]
    public void ConfigureDatabase()
    {
        //var connectionString = Environment.GetEnvironmentVariable("SCHOOL_DB_CONNECTION")
        //    ?? "Server=localhost;Port=3306;Database=school_demo;User ID=root;Password=123456;CharSet=utf8mb4;";

        //DAL.AddConnStr("school", connectionString, null, "mysql");


        var connectionString = Environment.GetEnvironmentVariable("SCHOOL_DB_CONNECTION") ?? ReadConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.WriteLine("请在 appsettings.json 的 ConnectionStrings:School 中配置 MySQL 连接字符串。");
            return;
        }
        DAL.AddConnStr("school", connectionString, null, "mysql");       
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
}
