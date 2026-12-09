using System.Text.Json;
using Microsoft.Playwright;
using TechTalk.SpecFlow;

namespace Playwright.Framework.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _scenarioContext;
        private static readonly string SauceDemoUrl = LoadSauceDemoUrl();

        public Hooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario(Order = 1)]
        public async Task SetupBrowserAsync()
        {
            var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            _scenarioContext.Set(playwright);
            _scenarioContext.Set(browser);
            _scenarioContext.Set(context);
            _scenarioContext.Set(page);
        }

        [BeforeScenario("sauceDemo", Order = 2)]
        public async Task OpenSauceDemoAsync()
        {
            var page = _scenarioContext.Get<IPage>();
            await page.GotoAsync(SauceDemoUrl);
        }

        [AfterScenario]
        public async Task TeardownAsync()
        {
            if (_scenarioContext.TryGetValue<IPage>(out var page))
            {
                await page.CloseAsync();
            }

            if (_scenarioContext.TryGetValue<IBrowserContext>(out var context))
            {
                await context.CloseAsync();
            }

            if (_scenarioContext.TryGetValue<IBrowser>(out var browser))
            {
                await browser.CloseAsync();
            }

            if (_scenarioContext.TryGetValue<IPlaywright>(out var playwright))
            {
                playwright.Dispose();
            }
        }

        private static string LoadSauceDemoUrl()
        {
            var configPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Config.json");
            using var stream = File.OpenRead(configPath);
            using var document = JsonDocument.Parse(stream);
            return document.RootElement.GetProperty("sauceDemoUrl").GetString()
                ?? throw new InvalidOperationException("Missing 'sauceDemoUrl' in Resources/Config.json.");
        }
    }
}
