using Microsoft.Playwright;
using Playwright.Framework.Pages;
using TechTalk.SpecFlow;

namespace Playwright.Framework.StepDefinitions
{
    [Binding]
    public class SauceDemoShoppingCartSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private SauceDemoInventoryPage InventoryPage => new(_scenarioContext.Get<IPage>());
        private SauceDemoCartPage CartPage => new(_scenarioContext.Get<IPage>());

        public SauceDemoShoppingCartSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [When(@"I open the shopping cart and remove ""(.*)""")]
        public async Task WhenIOpenTheShoppingCartAndRemove(string productName)
        {
            await InventoryPage.GoToCartAsync();
            await CartPage.AssertPageIsDisplayedAsync();
            await CartPage.RemoveProductAsync(productName);
        }

        [Then(@"the shopping cart should be empty")]
        public async Task ThenTheShoppingCartShouldBeEmpty() =>
            await CartPage.AssertCartIsEmptyAsync();
    }
}
