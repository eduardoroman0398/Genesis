using NUnit.Framework;
using Reqnroll;
using GenesisWebAutomation.PageObjects;

namespace GenesisWebAutomation.StepDefinitions;

[Binding]
public class LoginStepDefinitions
{
    private readonly ScenarioContext _scenarioContext;
    private LoginPage _loginPage = null!;
    private DashboardPage _dashboardPage = null!;

    public LoginStepDefinitions(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario]
    public void BeforeScenario()
    {
        var driver = _scenarioContext.ScenarioContainer.Resolve<OpenQA.Selenium.IWebDriver>();
        _loginPage = new LoginPage(driver);
        _dashboardPage = new DashboardPage(driver);
    }

    [Given(@"el usuario está en la página de login")]
    public void GivenElUsuarioEstaEnLaPaginaDeLogin()
    {
        _loginPage.NavigateToLoginPage();
    }

    [When(@"el usuario ingresa credenciales válidas")]
    public void WhenElUsuarioIngresaCredencialesValidas()
    {
        _loginPage.LoginWithDefaultCredentials();
    }

    [When(@"el usuario ingresa el email ""(.*)""")]
    public void WhenElUsuarioIngresaElEmail(string email)
    {
        _loginPage.EnterEmail(email);
    }

    [When(@"el usuario ingresa el password ""(.*)""")]
    public void WhenElUsuarioIngresaElPassword(string password)
    {
        _loginPage.EnterPassword(password);
    }

    [When(@"hace clic en el botón de Sign In")]
    public void WhenHaceClicEnElBotonDeSignIn()
    {
        _loginPage.ClickSignInButton();
        Thread.Sleep(2000); // Esperar a que se procese el login
    }

    [Then(@"el usuario debe ser redirigido al dashboard")]
    public void ThenElUsuarioDebeSerRedirigidoAlDashboard()
    {
        Assert.That(_dashboardPage.IsDashboardDisplayed(), Is.True,
            "El usuario no fue redirigido al dashboard");
    }

    [Then(@"la URL no debe contener ""(.*)""")]
    public void ThenLaURLNoDebeContener(string texto)
    {
        var driver = _scenarioContext.ScenarioContainer.Resolve<OpenQA.Selenium.IWebDriver>();
        Assert.That(driver.Url, Does.Not.Contain(texto),
            $"La URL contiene '{texto}' cuando no debería");
    }

    [Then(@"el usuario debe permanecer en la página de login")]
    public void ThenElUsuarioDebePermanecerEnLaPaginaDeLogin()
    {
        var driver = _scenarioContext.ScenarioContainer.Resolve<OpenQA.Selenium.IWebDriver>();
        Assert.That(driver.Url, Does.Contain("sign-in"),
            "El usuario no está en la página de login");
    }

    [Then(@"la URL debe contener ""(.*)""")]
    public void ThenLaURLDebeContener(string texto)
    {
        var driver = _scenarioContext.ScenarioContainer.Resolve<OpenQA.Selenium.IWebDriver>();
        Assert.That(driver.Url, Does.Contain(texto),
            $"La URL no contiene '{texto}'");
    }

    [Then(@"el formulario de login debe estar visible")]
    public void ThenElFormularioDeLoginDebeEstarVisible()
    {
        Assert.That(_loginPage.IsLoginPageDisplayed(), Is.True,
            "El formulario de login no está visible");
    }

    [Then(@"el campo de email debe estar visible")]
    public void ThenElCampoDeEmailDebeEstarVisible()
    {
        Assert.That(_loginPage.IsLoginPageDisplayed(), Is.True);
    }

    [Then(@"el campo de password debe estar visible")]
    public void ThenElCampoDePasswordDebeEstarVisible()
    {
        Assert.That(_loginPage.IsLoginPageDisplayed(), Is.True);
    }

    [Then(@"el botón de Sign In debe estar visible")]
    public void ThenElBotonDeSignInDebeEstarVisible()
    {
        Assert.That(_loginPage.IsLoginPageDisplayed(), Is.True);
    }

    [Then(@"el link de Forgot Password debe estar visible")]
    public void ThenElLinkDeForgotPasswordDebeEstarVisible()
    {
        Assert.That(_loginPage.IsForgotPasswordLinkDisplayed(), Is.True,
            "El link de Forgot Password no está visible");
    }

    [Then(@"el resultado del login debe ser ""(.*)""")]
    public void ThenElResultadoDelLoginDebeSer(string resultado)
    {
        var driver = _scenarioContext.ScenarioContainer.Resolve<OpenQA.Selenium.IWebDriver>();

        if (resultado.ToLower() == "exitoso")
        {
            Assert.That(_dashboardPage.IsDashboardDisplayed(), Is.True,
                "El login debería ser exitoso pero falló");
        }
        else
        {
            Assert.That(driver.Url, Does.Contain("sign-in"),
                "El login debería fallar pero fue exitoso");
        }
    }
}
