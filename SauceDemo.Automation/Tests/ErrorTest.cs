using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using SauceDemo.Automation.Pages;

namespace SauceDemo.Automation.Tests;

[TestFixture]

public class ErrorTests : BaseTest
{
    [TestCase("error_user", "secret_sauce")]
    public async Task AddItem_BoltTShirtForErrorUser_FailsToAddToCart(string username, string password)
    {
        var loginPage = new LoginPage(Page);
        var inventoryPage = new InventoryPage(Page);
        await loginPage.GotoAsync();
        await loginPage.LoginAsync(username, password);
        await inventoryPage.AddItemToCartAsync("sauce-labs-bolt-t-shirt");
        // Check that the cart badge is not displayed for the error_user
        var cartBadgeVisible = await inventoryPage.CartBadge.IsVisibleAsync();

        // Assert that the cart badge is not visible for the error_user
        Assert.IsFalse(cartBadgeVisible, "Cart badge should not be visible for error_user after adding an item to the cart.");
    }
    [TestCase("error_user", "secret_sauce")]
    public async Task CheckoutForm_EnteringLastNameForErrorUser_DoesNotAcceptInput(string username, string password)
    {
        var loginPage = new LoginPage(Page);
        var inventoryPage = new InventoryPage(Page);
        var cartPage = new CartPage(Page);
        var checkoutPage = new CheckoutPage(Page);

        await loginPage.GotoAsync();
        await loginPage.LoginAsync(username, password);
        await inventoryPage.AddItemToCartAsync("sauce-labs-backpack");
        await inventoryPage.OpenCartAsync();
        await cartPage.ClickCheckoutButtonAsync();
        await checkoutPage.FillCheckoutFormAsync("John", "Doe", "12345");
        // Check that the last name field is not accepted for the error_user
        var actualLastName = await checkoutPage.LastName.InputValueAsync();

        // Assert that the last name field is empty for the error_user
        Assert.That(actualLastName, Is.Empty, "Bug not triggered: last name field is not empty for error_user.");
    }

    [TestCase("error_user", "secret_sauce")]

    public async Task FinishCheckout_TriggeredByErrorUser_ThrowsJsConsoleError(string username, string password)
    {

        // Create a list to store any errors that occur during the test
        var errors = new List<string>();
        // Subscribe to the PageError event to capture any errors that occur during the test
        Page.PageError += (_, error) => errors.Add(error);

        // Create an instance of the login page
        var loginPage = new LoginPage(Page);
        var inventoryPage = new InventoryPage(Page);
        var cartPage = new CartPage(Page);
        var checkoutPage = new CheckoutPage(Page);

        // Navigate to the login page and attempt to log in
        await loginPage.GotoAsync();
        await loginPage.LoginAsync(username, password);
        await inventoryPage.AddItemToCartAsync("sauce-labs-backpack");
        await inventoryPage.OpenCartAsync();
        await cartPage.ClickCheckoutButtonAsync();
        await checkoutPage.FillCheckoutFormAsync("John", "Doe", "12345");
        await checkoutPage.ClickContinueButtonAsync();
        await checkoutPage.ClickFinishButtonAsync();

        // Check that the user is redirected to the checkout complete page after clicking the finish button
        // await Expect(Page).ToHaveURLAsync("https://www.saucedemo.com/checkout-complete.html");
        // Redirecting fails for the error_user, so we will check for the presence of the error message instead

        // Check that the error message is displayed on the checkout complete page
        TestContext.WriteLine("Captured JS Errors:");
        foreach (var err in errors)
        {
            TestContext.WriteLine(err);
        }

        // Check that the errors list is not empty, indicating that a JS error occurred during the test
        Assert.That(errors, Is.Not.Empty, "Expected JS error in browser console, but list is empty!");
    }
}