using NUnit.Framework;
using Selenium.Aquality.Framework.Pages;
using TechTalk.SpecFlow;

namespace Selenium.Aquality.Framework.StepDefinitions
{
    [Binding]
    public class AuthenticationSteps
    {
        private readonly SauceDemoLoginPage _loginPage = new();

        [When(@"I log in with ""(.*)"" and ""(.*)""")]
        public void WhenILogInWithAnd(string username, string password)
        {
            _loginPage.Login(username, password);
        }

        [Then(@"I should see error message ""(.*)""")]
        public void ThenIShouldSeeErrorMessage(string expectedMessage)
        {
            Assert.That(_loginPage.IsErrorDisplayed(), Is.True, "Expected login error message was not displayed.");
            Assert.That(_loginPage.GetErrorMessageText().Trim(), Is.EqualTo(expectedMessage));
        }
    }
}