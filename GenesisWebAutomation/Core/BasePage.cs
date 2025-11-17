using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace GenesisWebAutomation.Core;

public class BasePage
{
    protected IWebDriver Driver;
    protected WebDriverWait Wait;
    protected ConfigurationManager Config;

    public BasePage(IWebDriver driver)
    {
        Driver = driver;
        Config = ConfigurationManager.Instance;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(Config.GetExplicitWait()));
    }

    // Métodos de espera
    protected IWebElement WaitForElementToBeVisible(By locator)
    {
        return Wait.Until(driver =>
        {
            var element = driver.FindElement(locator);
            return element.Displayed ? element : null;
        });
    }

    protected IWebElement WaitForElementToBeClickable(By locator)
    {
        return Wait.Until(driver =>
        {
            var element = driver.FindElement(locator);
            return element.Displayed && element.Enabled ? element : null;
        });
    }

    protected void WaitForElementToDisappear(By locator)
    {
        Wait.Until(driver =>
        {
            try
            {
                var elements = driver.FindElements(locator);
                return elements.Count == 0 || !elements[0].Displayed;
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
        });
    }

    // Métodos de interacción
    protected void Click(By locator)
    {
        WaitForElementToBeClickable(locator).Click();
    }

    protected void SendKeys(By locator, string text)
    {
        var element = WaitForElementToBeVisible(locator);
        element.Clear();
        element.SendKeys(text);
    }

    protected string GetText(By locator)
    {
        return WaitForElementToBeVisible(locator).Text;
    }

    protected bool IsElementDisplayed(By locator, int timeoutInSeconds = 5)
    {
        try
        {
            var customWait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutInSeconds));
            return customWait.Until(driver =>
            {
                try
                {
                    return driver.FindElement(locator).Displayed;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
            });
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    protected void ScrollToElement(By locator)
    {
        var element = Driver.FindElement(locator);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
        Thread.Sleep(500); // Pequeña pausa para que el scroll se complete
    }

    protected void NavigateTo(string url)
    {
        Driver.Navigate().GoToUrl(url);
    }

    protected string GetCurrentUrl()
    {
        return Driver.Url;
    }

    protected string GetPageTitle()
    {
        return Driver.Title;
    }
}
