using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using System.Globalization;

namespace Selenium.Aquality.Framework.Pages
{
    public class SauceDemoInventoryPage : Form
    {
        private ILabel PageTitle => ElementFactory.GetLabel(By.CssSelector("[data-test='title']"), "Inventory Page Title");
        private IComboBox SortDropdown => ElementFactory.GetComboBox(By.CssSelector("[data-test='product-sort-container']"), "Product Sort Dropdown");
        private IButton CartLink => ElementFactory.GetButton(By.CssSelector("[data-test='shopping-cart-link']"), "Shopping Cart Link");
        private ILabel CartBadge => ElementFactory.GetLabel(By.CssSelector("[data-test='shopping-cart-badge']"), "Shopping Cart Badge");

        public SauceDemoInventoryPage() : base(By.Id("inventory_container"), "SauceDemo Inventory Page")
        {
        }

        public string GetTitleText() => PageTitle.GetText();
        public void SortBy(string sortOption) => SortDropdown.SelectByText(sortOption);
        public void SelectSortOption(string visibleText)
        {
            SortDropdown.SelectByText(visibleText);
        }

        public void GoToCart() => CartLink.Click();
        public void AssertSortedBy(string sortOption)
        {
            switch (sortOption)
            {
                case "Price (low to high)":
                    var ascPrices = GetProductPrices();
                    Assert.That(ascPrices, Is.Not.Empty);
                    Assert.That(ascPrices, Is.Ordered.Ascending, $"Prices not sorted Low to High: {string.Join(", ", ascPrices)}");
                    break;

                case "Price (high to low)":
                    var descPrices = GetProductPrices();
                    Assert.That(descPrices, Is.Not.Empty);
                    Assert.That(descPrices, Is.Ordered.Descending, $"Prices not sorted High to Low: {string.Join(", ", descPrices)}");
                    break;

                case "Name (A to Z)":
                    var names = GetProductNames();
                    Assert.That(names, Is.Not.Empty);
                    Assert.That(names, Is.Ordered.Ascending, $"Names not sorted A to Z: {string.Join(", ", names)}");
                    break;

                case "Name (Z to A)":
                    var descNames = GetProductNames();
                    Assert.That(descNames, Is.Not.Empty);
                    Assert.That(descNames, Is.Ordered.Descending, $"Names not sorted Z to A: {string.Join(", ", descNames)}");
                    break;

                default:
                    throw new ArgumentException($"Unsupported sort option: {sortOption}");
            }
        }

        public void AddProductToCart(string productName)
        {
            var slug = productName.Trim().ToLowerInvariant().Replace(" ", "-");
            var addButton = ElementFactory.GetButton(By.CssSelector($"[data-test='add-to-cart-{slug}']"), $"Add '{productName}' Button");
            addButton.Click();
        }

        public void AddProductsToCart(IEnumerable<string> productNames)
        {
            foreach (var name in productNames)
            {
                AddProductToCart(name);
            }
        }

        public void AssertCartBadgeCount(int expectedCount)
        {
            Assert.That(CartBadge.State.WaitForDisplayed(), Is.True, "Shopping cart badge was not displayed.");
            var actualCount = int.Parse(CartBadge.GetText().Trim(), CultureInfo.InvariantCulture);
            Assert.That(actualCount, Is.EqualTo(expectedCount), $"Expected cart badge count {expectedCount}, but got {actualCount}.");
        }

        private List<string> GetProductNames() =>
            ElementFactory.FindElements<ILabel>(By.CssSelector("[data-test='inventory-item-name']"), "Product Name")
                .Select(label => label.GetText().Trim())
                .ToList();

        private List<decimal> GetProductPrices() =>
            ElementFactory.FindElements<ILabel>(By.CssSelector("[data-test='inventory-item-price']"), "Product Price")
                .Select(label => decimal.Parse(label.GetText().Replace("$", "").Trim(), CultureInfo.InvariantCulture))
                .ToList();
    }
}