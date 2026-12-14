using System.Globalization;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using SauceDemo.Automation.Pages;

namespace SauceDemo.Automation.Tests;

[TestFixture]
public class E2ECheckoutTests : BaseTest
{
    [Test]
    public async Task CompletePurchaseShouldCalculateCorrectTotal()
    {
        var loginPage = new LoginPage(Page);
        var inventoryPage = new InventoryPage(Page);
        var cartPage = new CartPage(Page);
        var checkoutPage = new CheckoutPage(Page);

        // Navigate to the login page and perform login
        await loginPage.GotoAsync();
        await loginPage.LoginAsync("standard_user", "secret_sauce");
        await inventoryPage.AddItemToCartAsync("sauce-labs-backpack", "sauce-labs-bike-light");
        await Expect(inventoryPage.CartBadge).ToHaveTextAsync("2");
        await inventoryPage.OpenCartAsync();
        await cartPage.ClickCheckoutButtonAsync();
        await checkoutPage.FillCheckoutFormAsync("John", "Doe", "12345");
        await checkoutPage.ClickContinueButtonAsync();
        //Check that the total price is calculated correctly
        var priceTotalText = await checkoutPage.SubtotalLabel.InnerTextAsync();
        var taxText = await checkoutPage.TaxLabel.InnerTextAsync();
        var totalText = await checkoutPage.TotalLabel.InnerTextAsync();

        // Extract the numeric values from the text
        var priceTotal = decimal.Parse(priceTotalText.Replace("Item total: $", ""), CultureInfo.InvariantCulture);
        var tax = decimal.Parse(taxText.Replace("Tax: $", ""), CultureInfo.InvariantCulture);
        var total = decimal.Parse(totalText.Replace("Total: $", ""), CultureInfo.InvariantCulture);

        // Assert that the total is equal to the sum of priceTotal and tax
        Assert.AreEqual(priceTotal + tax, total, "Total price does not match the sum of item total and tax.");

        // Extract the numeric values from the text
        var itemPriceTexts = await checkoutPage.InventoryItemPrice.AllInnerTextsAsync();
        var expectedItemsSum = itemPriceTexts
            .Select(text => decimal.Parse(text.Replace("$", ""), CultureInfo.InvariantCulture))
            .Sum();
        // Assert that the price total matches the sum of individual item prices
        Assert.AreEqual(expectedItemsSum, priceTotal, "Item total does not match the sum of individual item prices.");

        await checkoutPage.FinishButton.ClickAsync();

        // to test screenshot+video on failure, uncomment the line below to trigger a failure
        //await Expect(checkoutPage.CompleteTitle).ToContainTextAsync("Some nonsense");

        await Expect(checkoutPage.CompleteTitle).ToContainTextAsync("Thank you for your order!");
    }
}