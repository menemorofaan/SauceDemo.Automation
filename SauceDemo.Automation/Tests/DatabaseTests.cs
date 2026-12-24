using System.Data;
using Dapper;
using Microsoft.Data.Sqlite;
using NUnit.Framework;
using SauceDemo.Automation.Api.Models;
using SauceDemo.Automation.Tests;

namespace SauceDemo.Automation.Tests;

[TestFixture]
public class DatabaseTests : DatabaseTestBase
{

    private void SeedBackpack()
    {
        _connection.Execute(
            "INSERT INTO Products (Name, Price) VALUES (@Name, @Price);",
            new { Name = "Sauce Labs Backpack", Price = 29.99m });
    }

    [Test]
    public void CanConnectToDatabase()
    {
        Assert.That(_connection.State, Is.EqualTo(ConnectionState.Open));
    }

    [Test]
    public void CanInsertAndCountProducts()
    {
        SeedBackpack();

        var count = _connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Products;");

        Assert.That(count, Is.EqualTo(1));
    }

    [Test]
    public void CanQueryProductById()
    {
        SeedBackpack();

        var product = _connection.QuerySingle<ProductDto>(
            "SELECT * FROM Products WHERE Id = @Id;",
            new { Id = 1 });

        Assert.Multiple(() =>
        {
            Assert.That(product.Id, Is.EqualTo(1));
            Assert.That(product.Name, Is.EqualTo("Sauce Labs Backpack"));
            Assert.That(product.Price, Is.EqualTo(29.99m));
        });
    }
}