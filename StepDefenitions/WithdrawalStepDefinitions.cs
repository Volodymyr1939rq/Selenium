using TechTalk.SpecFlow;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework;
using System;
using testLab2.PageObjects;
using System.Threading; // <-- ДОДАНО для Thread.Sleep

namespace testLab2
{
    [Binding]
    public sealed class WithdrawalStepDefinitions
    {
        private IWebDriver? _driver;
        private HomePage? _homePage;
        private CustomerLoginPage? _customerLoginPage;
        private AccountPage? _accountPage;

        private decimal _initialBalance;
        private decimal _withdrawAmount;

        [BeforeScenario]
        public void BeforeScenario()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            _homePage = new HomePage(_driver);
            _customerLoginPage = new CustomerLoginPage(_driver);
            _accountPage = new AccountPage(_driver);
        }

        [AfterScenario]
        public void AfterScenario()
        {
            Thread.Sleep(2000); // Пауза перед закриттям браузера, щоб побачити результат
            _driver?.Quit();
        }

        [Given(@"я, як клієнт ""(.*)"", увійшов до системи")]
        public void GivenClientIsLoggedIn(string userName)
        {
            _homePage!.GoToPage();
            Thread.Sleep(2000); // Пауза 1 сек

            _homePage.ClickCustomerLogin();
            Thread.Sleep(2000); // Пауза 1 сек

            _customerLoginPage!.SelectUser(userName);
            Thread.Sleep(2000); // Пауза 1 сек

            _customerLoginPage.ClickLogin();
            Thread.Sleep(2000); // Пауза 1.5 сек після логіну
        }

        [Given(@"я поповнюю рахунок на ""(.*)""")]
        public void GivenIDepositAmount(string amount)
        {
            _accountPage!.PerformDeposit(amount);
            Thread.Sleep(2000); // Пауза 1.5 сек після поповнення
            
            Assert.That(_accountPage.GetSuccessMessage(), Is.EqualTo("Deposit Successful"), "Поповнення рахунку не відбулося.");
        }

        [When(@"я переходжу до розділу зняття готівки 'Withdrawl'")]
        public void WhenNavigateToWithdrawalSection()
        {
            _initialBalance = _accountPage!.GetCurrentBalance();
            _accountPage.GoToWithdrawlTab();
            Thread.Sleep(2000); // Пауза 1 сек
        }

        [When(@"я вводжу суму ""(.*)"" для зняття")]
        public void WhenIEnterWithdrawalAmount(string amount)
        {
            _withdrawAmount = decimal.Parse(amount);
            _accountPage!.EnterWithdrawAmount(amount);
            Thread.Sleep(2000); // Пауза, щоб побачити введену суму
        }

        [When(@"я підтверджую операцію зняття")]
        public void WhenIConfirmTheWithdrawal()
        {
            _accountPage!.ClickWithdrawButton();
            Thread.Sleep(1000); // Пауза після натискання кнопки
        }

        [Then(@"я повинен побачити повідомлення про успіх ""(.*)""")]
        public void ThenIShouldSeeTheSuccessMessage(string expectedMessage)
        {
            string actualMessage = _accountPage!.GetSuccessMessage();
            Assert.That(actualMessage, Is.EqualTo(expectedMessage), "Повідомлення про успішну транзакцію не з'явилось або невірне.");
        }

        [Then(@"мій баланс на рахунку має відповідно зменшитись")]
        public void ThenMyBalanceShouldDecreaseAccordingly()
        {
            decimal expectedBalance = _initialBalance - _withdrawAmount;
            decimal actualBalance = _accountPage!.GetCurrentBalance();
            Assert.That(actualBalance, Is.EqualTo(expectedBalance), "Баланс на рахунку оновився неправильно.");
        }

        [Then(@"я повинен побачити повідомлення про помилку ""(.*)""")]
        public void ThenIShouldSeeTheErrorMessage(string expectedMessage)
        {
            string actualMessage = _accountPage!.GetSuccessMessage();
            Assert.That(actualMessage, Is.EqualTo(expectedMessage), "Повідомлення про помилку не з'явилось або невірне.");
        }
    }
}