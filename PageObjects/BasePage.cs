using OpenQA.Selenium;

public abstract class BasePage
{
    protected IWebDriver Driver;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
    }
}