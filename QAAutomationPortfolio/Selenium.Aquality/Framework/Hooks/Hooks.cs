using Aquality.Selenium.Browsers;
using Aquality.Selenium.Core.Utilities;
using TechTalk.SpecFlow;

namespace Selenium.Aquality.Framework.Hooks
{
    [Binding]
    internal class Hooks
    {
        private readonly Browser browser = AqualityServices.Browser;
        private static readonly JsonSettingsFile settings = new("config.json");

        [BeforeScenario(Order = 1)]
        public void SetupBrowser()
        {
            browser.Maximize();
        }

        [BeforeScenario("sauceDemo", Order = 2)]
        public void OpenSauceDemo()
        {
            browser.GoTo(settings.GetValue<string>("sauceDemoUrl"));
        }

        [BeforeScenario("practiceSite", Order = 2)]
        public void OpenPracticeSite()
        {
            browser.GoTo(settings.GetValue<string>("practiceSiteUrl"));
        }

        [AfterScenario]
        public void Teardown()
        {
            browser.Quit();
        }
    }
}