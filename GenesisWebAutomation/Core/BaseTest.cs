using NUnit.Framework;
using OpenQA.Selenium;

namespace GenesisWebAutomation.Core;

public class BaseTest
{
    protected IWebDriver Driver = null!;
    protected ConfigurationManager Config = null!;

    [SetUp]
    public void SetUp()
    {
        Config = ConfigurationManager.Instance;
        Driver = DriverManager.GetDriver();
    }

    [TearDown]
    public void TearDown()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            if (Config.GetScreenshotOnFailure())
            {
                DriverManager.TakeScreenshot(TestContext.CurrentContext.Test.Name);
            }
        }

        DriverManager.QuitDriver();
    }
}
