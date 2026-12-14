using Microsoft.Playwright;
using NUnit.Framework.Interfaces;

namespace SauceDemo.Automation.Pages;

public class CheckoutPage
{
    // Browser page storage field
    private readonly IPage _page;

    // Constructor to initialize the CheckoutPage with a Playwright page instance
    public CheckoutPage(IPage page)
    {
        _page = page;
    }

    // Page Element Locators
    public ILocator FirstName => _page.Locator("[data-test='firstName']");
    public ILocator LastName => _page.Locator("[data-test='lastName']");
    public ILocator PostalCode => _page.Locator("[data-test='postalCode']");
    public ILocator ContinueButton => _page.Locator("[data-test='continue']");
    public ILocator CancelButton => _page.Locator("[data-test='cancel']");
    public ILocator ErrorButton => _page.Locator("[data-test='error-button']");
    public ILocator ErrorMessage => _page.Locator("[data-test='error']");
    public ILocator PriceTotal => _page.Locator("[data-test='subtotal-label']");
    public ILocator Tax => _page.Locator("[data-test='tax-label']");
    public ILocator Total => _page.Locator("[data-test='total-label']");
    public ILocator FinishButton => _page.Locator("[data-test='finish']");
    public ILocator CompleteTitle => _page.Locator("[data-test='complete-header']");
    public ILocator SubtotalLabel => _page.Locator("[data-test='subtotal-label']");
    public ILocator TaxLabel => _page.Locator("[data-test='tax-label']");
    public ILocator TotalLabel => _page.Locator("[data-test='total-label']");
    public ILocator InventoryItemPrice => _page.Locator("[data-test='inventory-item-price']");

    // Action Methods
    // Method to click the checkout button
    public async Task ClickContinueButtonAsync()
    {
        await ContinueButton.ClickAsync();
    }
    // Method to click the cancel button
    public async Task ClickCancelButtonAsync()
    {
        await CancelButton.ClickAsync();
    }
    // Method to click the error button
    public async Task ClickErrorButtonAsync()
    {
        await ErrorButton.ClickAsync();
    }
    // Method to fill the checkout form with the provided first name, last name, and postal code
    public async Task FillCheckoutFormAsync(string firstName, string lastName, string postalCode)
    {
        await FirstName.FillAsync(firstName);
        await LastName.FillAsync(lastName);
        await PostalCode.FillAsync(postalCode);
    }
    // Method to get the price total from the checkout page
    public async Task<string> GetPriceTotalAsync()
    {
        return await PriceTotal.InnerTextAsync();
    }
    // Method to get the tax amount from the checkout page
    public async Task<string> GetTaxAsync()
    {
        return await Tax.InnerTextAsync();
    }
    // Method to get the total amount from the checkout page
    public async Task<string> GetTotalAsync()
    {
        return await Total.InnerTextAsync();
    }
    // Method to click the finish button
    public async Task ClickFinishButtonAsync()
    {
        await FinishButton.ClickAsync();
    }
}