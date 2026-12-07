using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using NUnit.Framework;
using OpenQA.Selenium;

namespace Selenium.Aquality.Framework.Pages
{
    public class SauceDemoCartPage : Form
    {
        private ILabel CartBadge => ElementFactory.GetLabel(By.CssSelector("[data-test='shopping-cart-badge']"), "Shopping Cart Badge");

        public SauceDemoCartPage() : base(By.Id("cart_contents_container"), "SauceDemo Cart Page")
        {
        }

        public void RemoveProduct(string productName)
        {
            var slug = productName.Trim().ToLowerInvariant().Replace(" ", "-");
            var removeButton = ElementFactory.GetButton(By.CssSelector($"[data-test='remove-{slug}']"), $"Remove '{productName}' Button");
            removeButton.Click();
        }

        public void AssertCartIsEmpty()
        {
            var remainingItems = ElementFactory.FindElements<ILabel>(By.CssSelector("[data-test='inventory-item']"), "Cart Item");
            Assert.Multiple(() =>
            {
                Assert.That(remainingItems, Is.Empty, "Expected cart item list to be empty after removal.");
                Assert.That(CartBadge.State.WaitForNotExist(), Is.True, "Expected shopping cart badge to disappear when cart is empty.");
            });
        }
    }
}