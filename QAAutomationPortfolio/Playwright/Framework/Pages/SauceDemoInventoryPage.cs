using System.Globalization;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Playwright.Framework.Pages
{
    public class SauceDemoInventoryPage
    {
        private readonly IPage _page;

        private ILocator InventoryContainer => _page.Locator("#inventory_container").First;
        private ILocator SortDropdown => _page.Locator("[data-test='product-sort-container']");
        private ILocator CartLink => _page.Locator("[data-test='shopping-cart-link']");
        private ILocator CartBadge => _page.Locator("[data-test='shopping-cart-badge']");
        private ILocator ProductNames => _page.Locator("[data-test='inventory-item-name']");
        private ILocator ProductPrices => _page.Locator("[data-test='inventory-item-price']");

        public SauceDemoInventoryPage(IPage page)
        {
            _page = page;
        }

        public async Task AssertPageIsDisplayedAsync() =>
            await Expect(InventoryContainer).ToBeVisibleAsync();

        public async Task SelectSortOptionAsync(string visibleText) =>
            await SortDropdown.SelectOptionAsync(new SelectOptionValue { Label = visibleText });

        public async Task GoToCartAsync() =>
            await CartLink.ClickAsync();

        public async Task AssertSortedByAsync(string sortOption)
        {
            switch (sortOption)
            {
                case "Price (low to high)":
                    var ascPrices = await GetProductPricesAsync();
                    Assert.That(ascPrices, Is.Not.Empty);
                    Assert.That(ascPrices, Is.Ordered.Ascending, $"Prices not sorted Low to High: {string.Join(", ", ascPrices)}");
                    break;

                case "Price (high to low)":
                    var descPrices = await GetProductPricesAsync();
                    Assert.That(descPrices, Is.Not.Empty);
                    Assert.That(descPrices, Is.Ordered.Descending, $"Prices not sorted High to Low: {string.Join(", ", descPrices)}");
                    break;

                case "Name (A to Z)":
                    var ascNames = await GetProductNamesAsync();
                    Assert.That(ascNames, Is.Not.Empty);
                    Assert.That(ascNames, Is.Ordered.Ascending, $"Names not sorted A to Z: {string.Join(", ", ascNames)}");
                    break;

                case "Name (Z to A)":
                    var descNames = await GetProductNamesAsync();
                    Assert.That(descNames, Is.Not.Empty);
                    Assert.That(descNames, Is.Ordered.Descending, $"Names not sorted Z to A: {string.Join(", ", descNames)}");
                    break;

                default:
                    throw new ArgumentException($"Unsupported sort option: {sortOption}");
            }
        }

        public async Task AddProductToCartAsync(string productName)
        {
            var slug = productName.Trim().ToLowerInvariant().Replace(" ", "-");
            await _page.Locator($"[data-test='add-to-cart-{slug}']").ClickAsync();
        }

        public async Task AddProductsToCartAsync(IEnumerable<string> productNames)
        {
            foreach (var name in productNames)
            {
                await AddProductToCartAsync(name);
            }
        }

        public async Task AssertCartBadgeCountAsync(int expectedCount)
        {
            await Expect(CartBadge).ToBeVisibleAsync();
            await Expect(CartBadge).ToHaveTextAsync(expectedCount.ToString(CultureInfo.InvariantCulture));
        }

        private async Task<List<string>> GetProductNamesAsync()
        {
            await Expect(ProductNames.First).ToBeVisibleAsync();
            var rawNames = await ProductNames.AllInnerTextsAsync();
            return rawNames.Select(name => name.Trim()).ToList();
        }

        private async Task<List<decimal>> GetProductPricesAsync()
        {
            await Expect(ProductPrices.First).ToBeVisibleAsync();
            var rawPrices = await ProductPrices.AllInnerTextsAsync();
            return rawPrices
                .Select(price => decimal.Parse(price.Replace("$", "").Trim(), CultureInfo.InvariantCulture))
                .ToList();
        }
    }
}
