using System.Globalization;
using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using NUnit.Framework;
using OpenQA.Selenium;

namespace PriusParts.Framework.Pages
{
    public class PracticeSoftwareTestingCartPage : Form
ge : Form
    {
        private ILabel CartTotalLabel => ElementFactory.GetLabel(By.CssSelector("[data-test='cart-total']"), "Cart Total");

        public PracticeSoftwareTestingCartPage() : base(By.CssSelector("[data-test='product-quantity']"), "Practice Software Testing Cart Page")
        {
        }

        public void UpdateQuantity(string productName, int newQuantity)
        {
            var unitPrice = GetUnitPrice(productName);
            var expectedSubtotal = unitPrice * newQuantity;

            var quantityInput = GetQuantityInput(productName);
            quantityInput.ClearAndType(newQuantity.ToString(CultureInfo.InvariantCulture));
            quantityInput.SendKeys(Keys.Tab);

            AqualityServices.ConditionalWait.WaitFor<bool>(
                _ => GetLineSubtotal(productName) == expectedSubtotal,
                message: $"Line subtotal for '{productName}' did not update to {expectedSubtotal:F2}.");
        }

        public void AssertDynamicSubtotalAndTotal(string productName, int expectedQuantity)
        {
            var unitPrice = GetUnitPrice(productName);
            var expectedSubtotal = unitPrice * expectedQuantity;

            AqualityServices.ConditionalWait.WaitFor<bool>(
                _ => GetLineSubtotal(productName) == expectedSubtotal && ParseCurrency(CartTotalLabel.GetText()) == expectedSubtotal,
                message: $"Line subtotal or cart total did not update to {expectedSubtotal:F2}.");

            var actualLineSubtotal = GetLineSubtotal(productName);
            var actualCartTotal = ParseCurrency(CartTotalLabel.GetText());

            Assert.Multiple(() =>
            {
                Assert.That(actualLineSubtotal, Is.EqualTo(expectedSubtotal),
                    $"Expected line subtotal {expectedSubtotal:F2} ({unitPrice:F2} x {expectedQuantity}), but got {actualLineSubtotal:F2}.");
                Assert.That(actualCartTotal, Is.EqualTo(expectedSubtotal),
                    $"Expected cart total {expectedSubtotal:F2}, but got {actualCartTotal:F2}.");
            });
        }

        private ITextBox GetQuantityInput(string productName) =>
            ElementFactory.GetTextBox(
                By.XPath($"//tr[.//*[@data-test='product-title'][contains(normalize-space(), '{productName}')]]//*[@data-test='product-quantity']"),
                $"Quantity Input for '{productName}'");

        private decimal GetUnitPrice(string productName)
        {
            var priceLabel = ElementFactory.GetLabel(
                By.XPath($"//tr[.//*[@data-test='product-title'][contains(normalize-space(), '{productName}')]]//*[@data-test='product-price']"),
                $"Unit Price for '{productName}'");
            return ParseCurrency(priceLabel.GetText());
        }

        private decimal GetLineSubtotal(string productName)
        {
            var linePriceLabel = ElementFactory.GetLabel(
                By.XPath($"//tr[.//*[@data-test='product-title'][contains(normalize-space(), '{productName}')]]//*[@data-test='line-price']"),
                $"Line Price for '{productName}'");
            return ParseCurrency(linePriceLabel.GetText());
        }

        private static decimal ParseCurrency(string rawText) =>
            decimal.Parse(rawText.Replace("$", "").Trim(), CultureInfo.InvariantCulture);
    }
}