using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Playwright.Framework.Pages
{
    public class SauceDemoLoginPage
    {
        private readonly IPage _page;

        private ILocator UsernameInput => _page.Locator("#user-name");
        private ILocator PasswordInput => _page.Locator("#password");
        private ILocator LoginButton => _page.Locator("#login-button");
        private ILocator ErrorMessage => _page.Locator("[data-test='error']");

        public SauceDemoLoginPage(IPage page)
        {
            _page = page;
        }

        public async Task EnterUsernameAsync(string username) =>
            await UsernameInput.FillAsync(username);

        public async Task EnterPasswordAsync(string password) =>
            await PasswordInput.FillAsync(password);

        public async Task ClickLoginAsync() =>
            await LoginButton.ClickAsync();

        public async Task LoginAsync(string username, string password)
        {
            await EnterUsernameAsync(username);
            await EnterPasswordAsync(password);
            await ClickLoginAsync();
        }

        public async Task AssertErrorMessageAsync(string expectedMessage)
        {
            await Expect(ErrorMessage).ToBeVisibleAsync();
            await Expect(ErrorMessage).ToHaveTextAsync(expectedMessage);
        }
    }
}
