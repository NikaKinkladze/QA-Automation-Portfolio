using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Playwright.Framework.Pages
{
    public class SauceDemoCartPage
    {
        private readonly IPage _page;

        private ILocator CartContainer => _page.Locator("#cart_contents_container");
        private ILocator CartBadge => _page.Locator("[data-test='shopping-cart-badge']");
        private ILocator CartItems => _page.Locator("[data-test='inventory-item']");

        public SauceDemoCartPage(IPage page)
        {
            _page = page;
        }

        public async Task AssertPageIsDisplayedAsync() =>
            await Expect(CartContainer).ToBeVisibleAsync();

        public async Task RemoveProductAsync(string productName)
        {
            var slug = productName.Trim().ToLowerInvariant().Replace(" ", "-");
            await _page.Locator($"[data-test='remove-{slug}']").ClickAsync();
        }

        public async Task AssertCartIsEmptyAsync()
        {
            await Expect(CartItems).ToHaveCountAsync(0);
            await Expect(CartBadge).ToBeHiddenAsync();
        }
    }
}
