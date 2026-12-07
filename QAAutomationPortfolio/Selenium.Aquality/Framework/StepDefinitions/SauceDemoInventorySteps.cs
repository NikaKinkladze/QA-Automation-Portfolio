using Selenium.Aquality.Framework.Pages;
using TechTalk.SpecFlow;

namespace Selenium.Aquality.Framework.StepDefinitions
{
    [Binding]
    public class SauceDemoInventorySteps
    {
        private readonly SauceDemoInventoryPage _inventoryPage = new();

        [Then(@"I should see the inventory page")]
        public void ThenIShouldSeeTheInventoryPage()
        {
            Assert.Multiple(() =>
            {
                Assert.That(_inventoryPage.State.WaitForDisplayed(), Is.True, "Inventory container was not displayed.");
            });
        }

        [When(@"I sort products by ""(.*)""")]
        public void WhenISortProductsBy(string sortOption)
        {
            _inventoryPage.SelectSortOption(sortOption);
        }


        [Then(@"products should be sorted by ""(.*)""")]
        public void ThenProductsShouldBeSortedBy(string sortOption)
        {
            _inventoryPage.AssertSortedBy(sortOption);
        }

        [When(@"I add ""(.*)"" to the cart")]
        public void WhenIAddProductToTheCart(string productName) =>
            _inventoryPage.AddProductToCart(productName);

        [When(@"I add the following items to the cart:")]
        public void WhenIAddTheFollowingItemsToTheCart(Table table) =>
            _inventoryPage.AddProductsToCart(table.Rows.Select(row => row["ProductName"]));

        [Then(@"the cart badge count should be (\d+)")]
        public void ThenTheCartBadgeCountShouldBe(int expectedCount) =>
            _inventoryPage.AssertCartBadgeCount(expectedCount);
    }
}