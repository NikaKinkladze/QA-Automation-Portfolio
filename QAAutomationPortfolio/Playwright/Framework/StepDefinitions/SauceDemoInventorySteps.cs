using Microsoft.Playwright;
using Playwright.Framework.Pages;
using TechTalk.SpecFlow;

namespace Playwright.Framework.StepDefinitions
{
    [Binding]
    public class SauceDemoInventorySteps
    {
        private readonly ScenarioContext _scenarioContext;
        private SauceDemoInventoryPage InventoryPage => new(_scenarioContext.Get<IPage>());

        public SauceDemoInventorySteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Then(@"I should see the inventory page")]
        public async Task ThenIShouldSeeTheInventoryPage() =>
            await InventoryPage.AssertPageIsDisplayedAsync();

        [When(@"I sort products by ""(.*)""")]
        public async Task WhenISortProductsBy(string sortOption) =>
            await InventoryPage.SelectSortOptionAsync(sortOption);

        [Then(@"products should be sorted by ""(.*)""")]
        public async Task ThenProductsShouldBeSortedBy(string sortOption) =>
            await InventoryPage.AssertSortedByAsync(sortOption);

        [When(@"I add ""(.*)"" to the cart")]
        public async Task WhenIAddProductToTheCart(string productName) =>
            await InventoryPage.AddProductToCartAsync(productName);

        [When(@"I add the following items to the cart:")]
        public async Task WhenIAddTheFollowingItemsToTheCart(Table table) =>
            await InventoryPage.AddProductsToCartAsync(table.Rows.Select(row => row["ProductName"]));

        [Then(@"the cart badge count should be (\d+)")]
        public async Task ThenTheCartBadgeCountShouldBe(int expectedCount) =>
            await InventoryPage.AssertCartBadgeCountAsync(expectedCount);
    }
}
