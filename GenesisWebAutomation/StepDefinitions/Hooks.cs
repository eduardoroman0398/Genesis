using Reqnroll;
using OpenQA.Selenium;
using GenesisWebAutomation.Core;
using Reqnroll.Infrastructure;

namespace GenesisWebAutomation.StepDefinitions;

[Binding]
public class Hooks
{
    private readonly ISpecFlowOutputHelper _outputHelper;

    public Hooks(ISpecFlowOutputHelper outputHelper)
    {
        _outputHelper = outputHelper;
    }

    [BeforeScenario(Order = 1)]
    public void BeforeScenario(ScenarioContext scenarioContext)
    {
        var driver = DriverManager.GetDriver();
        scenarioContext.ScenarioContainer.RegisterInstanceAs<IWebDriver>(driver);

        _outputHelper.WriteLine($"=== Iniciando escenario: {scenarioContext.ScenarioInfo.Title} ===");
        _outputHelper.WriteLine($"Tags: {string.Join(", ", scenarioContext.ScenarioInfo.Tags)}");
    }

    [AfterScenario(Order = 1)]
    public void AfterScenario(ScenarioContext scenarioContext)
    {
        if (scenarioContext.TestError != null)
        {
            _outputHelper.WriteLine($"=== Error en escenario: {scenarioContext.ScenarioInfo.Title} ===");
            _outputHelper.WriteLine($"Error: {scenarioContext.TestError.Message}");

            if (ConfigurationManager.Instance.GetScreenshotOnFailure())
            {
                var testName = scenarioContext.ScenarioInfo.Title.Replace(" ", "_");
                DriverManager.TakeScreenshot(testName);
                _outputHelper.WriteLine("Screenshot capturado");
            }
        }
        else
        {
            _outputHelper.WriteLine($"=== Escenario completado exitosamente: {scenarioContext.ScenarioInfo.Title} ===");
        }

        DriverManager.QuitDriver();
    }

    [BeforeFeature]
    public static void BeforeFeature(FeatureContext featureContext)
    {
        Console.WriteLine($"=== Iniciando Feature: {featureContext.FeatureInfo.Title} ===");
    }

    [AfterFeature]
    public static void AfterFeature(FeatureContext featureContext)
    {
        Console.WriteLine($"=== Feature completado: {featureContext.FeatureInfo.Title} ===");
    }
}
