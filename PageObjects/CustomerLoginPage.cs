using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI; // <-- ОСЬ ЦЕЙ РЯДОК ПОТРІБНО ДОДАТИ

namespace testLab2.PageObjects
{
    public class CustomerLoginPage : BasePage
    {
        public CustomerLoginPage(IWebDriver driver) : base(driver) { }

        // Тепер помилки тут не буде
        private SelectElement UserSelectDropdown => new SelectElement(Driver.FindElement(By.Id("userSelect")));
        private IWebElement LoginButton => Driver.FindElement(By.CssSelector("button[type='submit']"));

        public void SelectUser(string userName)
        {
            UserSelectDropdown.SelectByText(userName);
        }

        public void ClickLogin()
        {
            LoginButton.Click();
        }
    }
}