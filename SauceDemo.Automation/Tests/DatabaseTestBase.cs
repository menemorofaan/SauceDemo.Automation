using Dapper;
using Microsoft.Data.Sqlite;

namespace SauceDemo.Automation.Tests;

public class DatabaseTestBase
{
    protected SqliteConnection _connection = null!;

    private const string CreateProductsTableSql = """
        CREATE TABLE Products (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            Price DECIMAL NOT NULL
        );
        """;

    [SetUp]
    public void Setup()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        _connection.Execute(CreateProductsTableSql);
    }

    [TearDown]
    public void TearDown()
    {
        _connection.Dispose();
    }
}