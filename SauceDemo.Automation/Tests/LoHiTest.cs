using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using SauceDemo.Automation.Pages;

namespace SauceDemo.Automation.Tests;

[TestFixture]

public class LohiTests : BaseTest
{
    [Test]
    public async Task SuccessfulLohiSortTest()
    {
        var loginPage = new LoginPage(Page);
        var inventoryPage = new InventoryPage(Page);

        await loginPage.GotoAsync();
        await loginPage.LoginAsync("standard_user", "secret_sauce");
        await inventoryPage.LohiSortAsync();

        // Get the list of product prices displayed on the page after sorting
        IReadOnlyList<string> priceStrings = await inventoryPage.InventoryItems.AllTextContentsAsync();

        // Convert the price strings to decimal values for comparison
        var actualPrices = priceStrings
        .Select(p => decimal.Parse(p.Replace("$", ""), System.Globalization.CultureInfo.InvariantCulture))
        .ToList();

        // Sort the actual prices to get the expected order for comparison
        var expectedSortedPrices = actualPrices.OrderBy(p => p).ToList();

        // Assert that the actual prices are equal to the expected sorted prices
        Assert.That(actualPrices, Is.EqualTo(expectedSortedPrices), "Goods are not sorted correctly!");
    }
}