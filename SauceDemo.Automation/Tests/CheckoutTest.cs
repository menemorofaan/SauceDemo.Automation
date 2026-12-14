using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using SauceDemo.Automation.Pages;

namespace SauceDemo.Automation.Tests;

[TestFixture]
public class CheckoutTests : BaseTest
{
    [TestCase("", "Doe", "12345", "Error: First Name is required")]
    [TestCase("John", "", "12345", "Error: Last Name is required")]
    [TestCase("John", "Doe", "", "Error: Postal Code is required")]

    // Test method to verify that the checkout process shows validation errors when required fields are missing
    public async Task Checkout_MissingFields_ShouldShowValidationError(
        string firstName, string lastName, string postalCode, string expectedError)
    {
        // Create instances of the page objects for login, inventory, cart, and checkout pages
        var loginPage = new LoginPage(Page);
        var inventoryPage = new InventoryPage(Page);
        var cartPage = new CartPage(Page);
        var checkoutPage = new CheckoutPage(Page);

        // Navigate to the login page, log in, add an item to the cart, and proceed to checkout
        await loginPage.GotoAsync();
        await loginPage.LoginAsync("standard_user", "secret_sauce");
        await inventoryPage.AddItemToCartAsync("sauce-labs-backpack");
        await inventoryPage.OpenCartAsync();
        await cartPage.ClickCheckoutButtonAsync();

        // Fill in the checkout form with the provided test case data and click the continue button
        await checkoutPage.FillCheckoutFormAsync(firstName, lastName, postalCode);
        await checkoutPage.ClickContinueButtonAsync();

        // Verify that the error message displayed on the page matches the expected error message
        await Expect(checkoutPage.ErrorMessage).ToContainTextAsync(expectedError);
    }
}