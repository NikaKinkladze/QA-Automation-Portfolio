using System.Linq;
using NUnit.Framework;
using PriusParts.Framework.Pages;
using TechTalk.SpecFlow;

namespace PriusParts.Framework.Steps
{
    [Binding]
    public class SauceDemoShoppingCartSteps
    {
        private readonly SauceDemoInventoryPage _inventoryPage = new();
        private readonly SauceDemoCartPage _cartPage = new();

        [When(@"I open the shopping cart and remove ""(.*)""")]
        public void WhenIOpenTheShoppingCartAndRemove(string productName)
        {
            _inventoryPage.GoToCart();
            Assert.That(_cartPage.State.WaitForDisplayed(), Is.True, "Shopping cart page did not load.");
            _cartPage.RemoveProduct(productName);
        }

        [Then(@"the cart badge count should be (\d+)")]
        public void ThenTheCartBadgeCountShouldBe(int expectedCount) =>
            _inventoryPage.AssertCartBadgeCount(expectedCount);

        [Then(@"the shopping cart should be empty")]
        public void ThenTheShoppingCartShouldBeEmpty() =>
            _cartPage.AssertCartIsEmpty();
    }
}