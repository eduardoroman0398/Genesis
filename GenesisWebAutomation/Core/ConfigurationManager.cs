using Microsoft.Extensions.Configuration;

namespace GenesisWebAutomation.Core;

public class ConfigurationManager
{
    private static ConfigurationManager? _instance;
    private readonly IConfiguration _configuration;

    private ConfigurationManager()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("Config/appsettings.json", optional: false, reloadOnChange: true);

        _configuration = builder.Build();
    }

    public static ConfigurationManager Instance
    {
        get
        {
            _instance ??= new ConfigurationManager();
            return _instance;
        }
    }

    public string GetBaseUrl() => _configuration["AppSettings:BaseUrl"] ?? throw new InvalidOperationException("BaseUrl not found");
    public string GetLoginUrl() => _configuration["AppSettings:LoginUrl"] ?? throw new InvalidOperationException("LoginUrl not found");
    public string GetBrowser() => _configuration["AppSettings:Browser"] ?? "Chrome";
    public int GetImplicitWait() => int.Parse(_configuration["AppSettings:ImplicitWait"] ?? "10");
    public int GetExplicitWait() => int.Parse(_configuration["AppSettings:ExplicitWait"] ?? "20");
    public int GetPageLoadTimeout() => int.Parse(_configuration["AppSettings:PageLoadTimeout"] ?? "30");
    public bool GetHeadless() => bool.Parse(_configuration["AppSettings:Headless"] ?? "false");
    public bool GetScreenshotOnFailure() => bool.Parse(_configuration["AppSettings:ScreenshotOnFailure"] ?? "true");
    public string GetUsername() => _configuration["Credentials:Username"] ?? throw new InvalidOperationException("Username not found");
    public string GetPassword() => _configuration["Credentials:Password"] ?? throw new InvalidOperationException("Password not found");
}
