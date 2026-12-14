using Microsoft.Playwright;

namespace SauceDemo.Automation.Pages;

public class LoginPage
{
    // Browser page storage field
    private readonly IPage _page;

    // Constructor to initialize the LoginPage with a Playwright page instance
    public LoginPage(IPage page)
    {
        _page = page;
    }

    // Send the user to the login page
    public ILocator UsernameInput => _page.Locator("[data-test='username']");
    public ILocator PasswordInput => _page.Locator("[data-test='password']");
    public ILocator LoginButton => _page.Locator("[data-test='login-button']");
    public ILocator ErrorMessage => _page.Locator("[data-test='error']");

    // Action Methods
    public async Task GotoAsync()
    {
        await _page.GotoAsync("https://www.saucedemo.com/");
    }

    // Method to perform login action
    public async Task LoginAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }
}