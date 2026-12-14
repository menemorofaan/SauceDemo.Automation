using Microsoft.Playwright;
using NUnit.Framework.Interfaces;

namespace SauceDemo.Automation.Pages;

public class InventoryPage
{
    // Browser page storage field
    private readonly IPage _page;

    // Constructor to initialize the InventoryPage with a Playwright page instance
    public InventoryPage(IPage page)
    {
        _page = page;
    }

    // Page Element Locators
    public ILocator Title => _page.Locator("[data-test='title']");
    public ILocator CartBadge => _page.Locator("[data-test='shopping-cart-badge']");
    public ILocator CartLink => _page.Locator("[data-test='shopping-cart-link']");
    public ILocator SortDropdown => _page.Locator("[data-test='product-sort-container']");
    public ILocator ItemPrices => _page.Locator("[data-test='inventory-item-price']");
    public ILocator MenuButton => _page.Locator("#react-burger-menu-btn");
    public ILocator ProductSortContainer => _page.Locator("[data-test='product-sort-container']");
    public ILocator InventoryItems => _page.Locator("[data-test='inventory-item-price']");

    // Action Methods
    // Method to add an items to the cart based on the provided item name
    public async Task AddItemToCartAsync(params string[] itemNames)
    {
        foreach (var name in itemNames)
        {
            await _page.Locator($"[data-test='add-to-cart-{name}']").ClickAsync();
        }
    }

    // Method to remove an item from the cart based on the provided item name
    public async Task RemoveItemFromCartAsync(string itemName)
    {
        await _page.Locator($"[data-test='remove-{itemName}']").ClickAsync();
    }

    // Method to sort items in the inventory page based on the provided option value
    public async Task SelectSortOptionAsync(string optionValue)
    {
        // "lohi" (low to high), "hilo" (high to low), "az", "za"
        await SortDropdown.SelectOptionAsync(optionValue);
    }
    // Method to open the shopping cart page
    public async Task OpenCartAsync()
    {
        await CartLink.ClickAsync();
    }
    // Method to log out from the inventory page
    public async Task LogoutAsync()
    {
        await MenuButton.ClickAsync();
        await _page.Locator("#logout_sidebar_link").ClickAsync();
    }
    // Method to change the sorting option of the products in the inventory page
    public async Task LohiSortAsync()
    {
        await ProductSortContainer.SelectOptionAsync(new[] { "lohi" });
    }
}