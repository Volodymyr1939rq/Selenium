using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace testLab2.PageObjects
{
    public class AccountPage : BasePage
    {
        public AccountPage(IWebDriver driver) : base(driver) { }

        // --- ЕЛЕМЕНТИ ДЛЯ ЗНЯТТЯ (Withdrawl) ---
        private IWebElement WithdrawlTabButton => Driver.FindElement(By.CssSelector("button[ng-click='withdrawl()']"));
        private IWebElement AmountInputWithdraw => Driver.FindElement(By.CssSelector("form[ng-submit='withdrawl()'] input"));
        private IWebElement WithdrawButton => Driver.FindElement(By.CssSelector("button[type='submit'].btn-default"));

        // +++ НОВІ ЕЛЕМЕНТИ ДЛЯ ПОПОВНЕННЯ (Deposit) +++
        private IWebElement DepositTabButton => Driver.FindElement(By.CssSelector("button[ng-click='deposit()']"));
        private IWebElement AmountInputDeposit => Driver.FindElement(By.CssSelector("form[ng-submit='deposit()'] input"));
        private IWebElement DepositButton => Driver.FindElement(By.CssSelector("form[ng-submit='deposit()'] button[type='submit']"));

        // --- ЗАГАЛЬНІ ЕЛЕМЕНТИ ---
        private IWebElement SuccessMessage => Driver.FindElement(By.CssSelector("span[ng-show='message']"));
        private IWebElement BalanceValue => Driver.FindElement(By.XPath("//div[contains(@class, 'center')]/strong[2]"));

        // --- МЕТОДИ ---

        // +++ НОВИЙ МЕТОД ДЛЯ ПОПОВНЕННЯ +++
        public void PerformDeposit(string amount)
        {
            DepositTabButton.Click();
            AmountInputDeposit.SendKeys(amount);
            DepositButton.Click();
        }

        public decimal GetCurrentBalance()
        {
            // Невелике очікування для стабілізації балансу на UI
            System.Threading.Thread.Sleep(500);
            return decimal.Parse(BalanceValue.Text);
        }

        public void GoToWithdrawlTab()
        {
            WithdrawlTabButton.Click();
        }

        public void EnterWithdrawAmount(string amount)
        {
            AmountInputWithdraw.SendKeys(amount);
        }

        public void ClickWithdrawButton()
        {
            WithdrawButton.Click();
        }

        public string GetSuccessMessage()
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            wait.Until(d => SuccessMessage.Displayed);
            return SuccessMessage.Text;
        }
    }
}