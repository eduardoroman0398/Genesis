using OpenQA.Selenium;
using GenesisWebAutomation.Core;

namespace GenesisWebAutomation.PageObjects;

public class LoginPage : BasePage
{
    // Locators
    private By EmailInput => By.Id("email");
    private By PasswordInput => By.Id("password");
    private By SignInButton => By.XPath("//button[contains(text(), 'Sign In') or contains(text(), 'Iniciar') or @type='submit']");
    private By ErrorMessage => By.CssSelector(".error-message, .alert-danger, [role='alert']");
    private By ForgotPasswordLink => By.XPath("//a[contains(text(), 'Forgot') or contains(text(), 'Olvidaste')]");

    public LoginPage(IWebDriver driver) : base(driver)
    {
    }

    // Métodos de acción
    public void NavigateToLoginPage()
    {
        NavigateTo(Config.GetLoginUrl());
    }

    public void EnterEmail(string email)
    {
        SendKeys(EmailInput, email);
    }

    public void EnterPassword(string password)
    {
        SendKeys(PasswordInput, password);
    }

    public void ClickSignInButton()
    {
        Click(SignInButton);
    }

    public void Login(string email, string password)
    {
        EnterEmail(email);
        EnterPassword(password);
        ClickSignInButton();
    }

    public void LoginWithDefaultCredentials()
    {
        Login(Config.GetUsername(), Config.GetPassword());
    }

    // Métodos de verificación
    public bool IsErrorMessageDisplayed()
    {
        return IsElementDisplayed(ErrorMessage, 5);
    }

    public string GetErrorMessage()
    {
        return GetText(ErrorMessage);
    }

    public bool IsLoginPageDisplayed()
    {
        return IsElementDisplayed(EmailInput, 5) &&
               IsElementDisplayed(PasswordInput, 5) &&
               IsElementDisplayed(SignInButton, 5);
    }

    public bool IsForgotPasswordLinkDisplayed()
    {
        return IsElementDisplayed(ForgotPasswordLink, 5);
    }
}
