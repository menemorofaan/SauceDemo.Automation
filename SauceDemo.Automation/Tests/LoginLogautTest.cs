using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using SauceDemo.Automation.Pages;

namespace SauceDemo.Automation.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    [TestCase("standard_user", "secret_sauce")]
    [TestCase("problem_user", "secret_sauce")]
    [TestCase("performance_glitch_user", "secret_sauce")]
    [TestCase("error_user", "secret_sauce")]
    [TestCase("visual_user", "secret_sauce")]
    public async Task LoginLogout_WithDifferentUsers_ShouldSucceed(string username, string password)
    {
        var loginPage = new LoginPage(Page);
        var inventoryPage = new InventoryPage(Page);

        await loginPage.GotoAsync();
        await loginPage.LoginAsync(username, password);
        await Expect(Page).ToHaveURLAsync("https://www.saucedemo.com/inventory.html");
        await inventoryPage.LogoutAsync();
    }
    [TestCase("", "secret_sauce", "Epic sadface: Username is required")]
    [TestCase("standard_user", "", "Epic sadface: Password is required")]
    [TestCase("fake_user", "secret_sauce", "Epic sadface: Username and password do not match any user in this service")]
    [TestCase("standard_user", "wrong_pass", "Epic sadface: Username and password do not match any user in this service")]
    [TestCase("locked_out_user", "secret_sauce", "Epic sadface: Sorry, this user has been locked out.")]
    public async Task Login_NegativeScenarios_ShouldShowCorrectError(
        string username,
        string password,
        string expectedErrorMessage)
    {
        var loginPage = new LoginPage(Page);
        await loginPage.GotoAsync();
        await loginPage.LoginAsync(username, password);
        await Expect(loginPage.ErrorMessage).ToContainTextAsync(expectedErrorMessage);
    }
}