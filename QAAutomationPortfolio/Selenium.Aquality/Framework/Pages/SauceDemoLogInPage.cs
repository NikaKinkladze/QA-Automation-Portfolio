using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace Selenium.Aquality.Framework.Pages
{
    public class SauceDemoLoginPage : Form
    {
        private ITextBox UsernameInput => ElementFactory.GetTextBox(By.Id("user-name"), "Username Input");
        private ITextBox PasswordInput => ElementFactory.GetTextBox(By.Id("password"), "Password Input");
        private IButton LoginButton => ElementFactory.GetButton(By.Id("login-button"), "Login Button");
        private ILabel ErrorMessage => ElementFactory.GetLabel(By.CssSelector("[data-test='error']"), "Login Error Message");

        public SauceDemoLoginPage() : base(By.Id("login-button"), "SauceDemo Login Page")
        {
        }

        public void EnterUsername(string username) => UsernameInput.ClearAndType(username);

        public void EnterPassword(string password) => PasswordInput.ClearAndType(password);

        public void ClickLogin() => LoginButton.Click();

        public void Login(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLogin();
        }

        public bool IsErrorDisplayed() => ErrorMessage.State.WaitForDisplayed();

        public string GetErrorMessageText()
        {
            ErrorMessage.State.WaitForDisplayed();
            return ErrorMessage.GetText();
        }
    }
}