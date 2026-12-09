using Microsoft.Playwright;
using Playwright.Framework.Pages;
using TechTalk.SpecFlow;

namespace Playwright.Framework.StepDefinitions
{
    [Binding]
    public class AuthenticationSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private SauceDemoLoginPage LoginPage => new(_scenarioContext.Get<IPage>());

        public AuthenticationSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [When(@"I log in with ""(.*)"" and ""(.*)""")]
        public async Task WhenILogInWithAnd(string username, string password) =>
            await LoginPage.LoginAsync(username, password);

        [Then(@"I should see error message ""(.*)""")]
        public async Task ThenIShouldSeeErrorMessage(string expectedMessage) =>
            await LoginPage.AssertErrorMessageAsync(expectedMessage);
    }
}
