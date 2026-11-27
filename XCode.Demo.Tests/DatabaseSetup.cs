using NUnit.Framework;
using XCode.DataAccessLayer;

namespace XCode.Demo.Tests;

[SetUpFixture]
public sealed class DatabaseSetup
{
    [OneTimeSetUp]
    public void ConfigureDatabase()
    {
        var connectionString = Environment.GetEnvironmentVariable("SCHOOL_DB_CONNECTION")
            ?? "Server=localhost;Port=3306;Database=school_demo;User ID=root;Password=123456;CharSet=utf8mb4;";

        DAL.AddConnStr("school", connectionString, null, "mysql");
    }
}
