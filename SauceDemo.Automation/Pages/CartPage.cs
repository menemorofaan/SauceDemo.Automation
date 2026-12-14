using Microsoft.Playwright;
using NUnit.Framework.Interfaces;

namespace SauceDemo.Automation.Pages;

public class CartPage
{
    // Browser page storage field
    private readonly IPage _page;

    // Constructor to initialize the CartPage with a Playwright page instance
    public CartPage(IPage page)
    {
        _page = page;
    }

    // Page Element Locators
    public ILocator CheckoutButton => _page.Locator("[data-test='checkout']");
    public ILocator ContinueShoppingButton => _page.Locator("[data-test='continue-shopping']");
    public ILocator RemoveButtons => _page.Locator("[data-test^='remove-']");
    public ILocator CartItemNames => _page.Locator("[data-test='inventory-item-name']");

    // Action Methods
    // Method to click the checkout button
    public async Task ClickCheckoutButtonAsync()
    {
        await CheckoutButton.ClickAsync();
    }
    // Method to click the continue shopping button
    public async Task ClickContinueShoppingButtonAsync()
    {
        await ContinueShoppingButton.ClickAsync();
    }
    // Method to remove an item from the cart based on the provided item name
    public async Task RemoveItemFromCartAsync(string itemName)
    {
        await _page.Locator($"[data-test='remove-{itemName}']").ClickAsync();
    }
    // Method to click on an item link based on the provided item name
    public async Task ClickItemLinkAsync(string itemName)
    {
        await _page.Locator($"[data-test='item-{itemName}-title-link']").ClickAsync();
    }
}