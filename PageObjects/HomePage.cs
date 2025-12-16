using OpenQA.Selenium;

namespace testLab2.PageObjects
{
    public class HomePage : BasePage
    {
        public HomePage(IWebDriver driver) : base(driver) { }

        private IWebElement CustomerLoginButton => Driver.FindElement(By.CssSelector("button[ng-click='customer()']"));

        public void GoToPage()
        {
            Driver.Navigate().GoToUrl("https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login");
        }

        public void ClickCustomerLogin()
        {
            CustomerLoginButton.Click();
        }
    }
}