using NUnit.Framework;
using GenesisWebAutomation.Core;
using GenesisWebAutomation.PageObjects;

namespace GenesisWebAutomation.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    private LoginPage _loginPage = null!;
    private DashboardPage _dashboardPage = null!;

    [SetUp]
    public new void SetUp()
    {
        base.SetUp();
        _loginPage = new LoginPage(Driver);
        _dashboardPage = new DashboardPage(Driver);
    }

    [Test]
    [Category("Smoke")]
    [Description("Verificar que la página de login se muestra correctamente")]
    public void VerifyLoginPageIsDisplayed()
    {
        // Arrange & Act
        _loginPage.NavigateToLoginPage();

        // Assert
        Assert.That(_loginPage.IsLoginPageDisplayed(), Is.True, "La página de login no se muestra correctamente");
        Assert.That(Driver.Url, Does.Contain("sign-in"), "La URL no contiene 'sign-in'");
    }

    [Test]
    [Category("Smoke")]
    [Description("Verificar login exitoso con credenciales válidas")]
    public void VerifySuccessfulLoginWithValidCredentials()
    {
        // Arrange
        _loginPage.NavigateToLoginPage();

        // Act
        _loginPage.LoginWithDefaultCredentials();

        // Assert
        Assert.That(_dashboardPage.IsDashboardDisplayed(), Is.True, "No se redirigió al dashboard después del login");
        Assert.That(Driver.Url, Does.Not.Contain("sign-in"), "La URL aún contiene 'sign-in' después del login exitoso");
    }

    [Test]
    [Category("Negative")]
    [Description("Verificar que el login falla con credenciales inválidas")]
    public void VerifyLoginFailsWithInvalidCredentials()
    {
        // Arrange
        _loginPage.NavigateToLoginPage();

        // Act
        _loginPage.Login("invalid@email.com", "wrongpassword");
        Thread.Sleep(2000); // Esperar a que aparezca el mensaje de error

        // Assert
        Assert.That(Driver.Url, Does.Contain("sign-in"), "El usuario fue redirigido a pesar de las credenciales incorrectas");
    }

    [Test]
    [Category("Negative")]
    [Description("Verificar que el login falla con email vacío")]
    public void VerifyLoginFailsWithEmptyEmail()
    {
        // Arrange
        _loginPage.NavigateToLoginPage();

        // Act
        _loginPage.Login("", Config.GetPassword());
        Thread.Sleep(1000);

        // Assert
        Assert.That(Driver.Url, Does.Contain("sign-in"), "El usuario fue redirigido a pesar del email vacío");
    }

    [Test]
    [Category("Negative")]
    [Description("Verificar que el login falla con password vacío")]
    public void VerifyLoginFailsWithEmptyPassword()
    {
        // Arrange
        _loginPage.NavigateToLoginPage();

        // Act
        _loginPage.Login(Config.GetUsername(), "");
        Thread.Sleep(1000);

        // Assert
        Assert.That(Driver.Url, Does.Contain("sign-in"), "El usuario fue redirigido a pesar del password vacío");
    }

    [Test]
    [Category("UI")]
    [Description("Verificar que el link de 'Forgot Password' está presente")]
    public void VerifyForgotPasswordLinkIsPresent()
    {
        // Arrange & Act
        _loginPage.NavigateToLoginPage();

        // Assert
        Assert.That(_loginPage.IsForgotPasswordLinkDisplayed(), Is.True, "El link de 'Forgot Password' no está presente");
    }
}
