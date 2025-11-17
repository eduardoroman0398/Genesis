using OpenQA.Selenium;
using GenesisWebAutomation.Core;

namespace GenesisWebAutomation.PageObjects;

public class DashboardPage : BasePage
{
    // Locators - Estos son genéricos, ajustar según la aplicación real
    private By DashboardHeader => By.CssSelector("h1, .dashboard-title, [class*='dashboard']");
    private By UserMenu => By.CssSelector("[class*='user-menu'], [class*='profile'], .dropdown-toggle");
    private By LogoutButton => By.XPath("//button[contains(text(), 'Logout') or contains(text(), 'Cerrar') or contains(text(), 'Salir')]");
    private By WelcomeMessage => By.CssSelector(".welcome-message, [class*='welcome']");

    public DashboardPage(IWebDriver driver) : base(driver)
    {
    }

    // Métodos de verificación
    public bool IsDashboardDisplayed()
    {
        try
        {
            // Esperar a que la URL cambie de la página de login
            Wait.Until(driver => !driver.Url.Contains("sign-in") && !driver.Url.Contains("login"));
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool IsUserMenuDisplayed()
    {
        return IsElementDisplayed(UserMenu, 10);
    }

    public string GetCurrentPageUrl()
    {
        return GetCurrentUrl();
    }

    public string GetPageTitle()
    {
        return Driver.Title;
    }

    // Métodos de acción
    public void ClickUserMenu()
    {
        if (IsUserMenuDisplayed())
        {
            Click(UserMenu);
        }
    }

    public void Logout()
    {
        ClickUserMenu();
        Click(LogoutButton);
    }
}
