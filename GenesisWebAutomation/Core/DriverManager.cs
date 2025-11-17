using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace GenesisWebAutomation.Core;

public class DriverManager
{
    private static ThreadLocal<IWebDriver> _driver = new ThreadLocal<IWebDriver>();
    private static ConfigurationManager _config = ConfigurationManager.Instance;

    public static IWebDriver GetDriver()
    {
        if (_driver.Value == null)
        {
            InitializeDriver();
        }
        return _driver.Value!;
    }

    private static void InitializeDriver()
    {
        string browser = _config.GetBrowser();
        bool headless = _config.GetHeadless();

        switch (browser.ToLower())
        {
            case "chrome":
                var chromeOptions = new ChromeOptions();
                if (headless)
                {
                    chromeOptions.AddArgument("--headless=new");
                }
                chromeOptions.AddArgument("--start-maximized");
                chromeOptions.AddArgument("--disable-gpu");
                chromeOptions.AddArgument("--no-sandbox");
                chromeOptions.AddArgument("--disable-dev-shm-usage");
                _driver.Value = new ChromeDriver(chromeOptions);
                break;

            case "firefox":
                var firefoxOptions = new FirefoxOptions();
                if (headless)
                {
                    firefoxOptions.AddArgument("--headless");
                }
                _driver.Value = new FirefoxDriver(firefoxOptions);
                break;

            case "edge":
                var edgeOptions = new EdgeOptions();
                if (headless)
                {
                    edgeOptions.AddArgument("--headless");
                }
                _driver.Value = new EdgeDriver(edgeOptions);
                break;

            default:
                throw new ArgumentException($"Browser '{browser}' is not supported");
        }

        _driver.Value.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(_config.GetImplicitWait());
        _driver.Value.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(_config.GetPageLoadTimeout());
    }

    public static void QuitDriver()
    {
        if (_driver.Value != null)
        {
            _driver.Value.Quit();
            _driver.Value.Dispose();
            _driver.Value = null!;
        }
    }

    public static void TakeScreenshot(string testName)
    {
        try
        {
            var screenshot = ((ITakesScreenshot)_driver.Value!).GetScreenshot();
            string screenshotPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Screenshots",
                $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png"
            );

            Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "Screenshots"));
            screenshot.SaveAsFile(screenshotPath);
            Console.WriteLine($"Screenshot saved: {screenshotPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to take screenshot: {ex.Message}");
        }
    }
}
