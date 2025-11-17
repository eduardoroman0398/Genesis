# Genesis Web Automation

Proyecto de automatización de pruebas web para la aplicación Genesis utilizando C#, .NET 9, NUnit, Reqnroll (SpecFlow), Selenium WebDriver y el patrón Page Object Model (POM).

## 🚀 Stack Tecnológico

- **Lenguaje**: C# con .NET 9
- **Framework de Testing**: NUnit 4.x
- **BDD Framework**: Reqnroll 2.x (sucesor de SpecFlow)
- **WebDriver**: Selenium WebDriver 4.x
- **Patrón de Diseño**: Page Object Model (POM)
- **Navegador**: Chrome (configurable para Firefox y Edge)

## 📋 Prerequisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Google Chrome (última versión)
- IDE: Visual Studio 2022, Rider o VS Code

## 🏗️ Estructura del Proyecto

```
GenesisWebAutomation/
├── Config/
│   └── appsettings.json          # Configuración del ambiente y credenciales
├── Core/
│   ├── BasePage.cs               # Clase base para Page Objects
│   ├── BaseTest.cs               # Clase base para tests
│   ├── ConfigurationManager.cs   # Gestor de configuración
│   └── DriverManager.cs          # Gestor del WebDriver
├── Features/
│   └── Login.feature             # Escenarios BDD en Gherkin
├── PageObjects/
│   ├── LoginPage.cs              # Page Object de Login
│   └── DashboardPage.cs          # Page Object de Dashboard
├── StepDefinitions/
│   ├── LoginStepDefinitions.cs   # Implementación de pasos BDD
│   └── Hooks.cs                  # Hooks de Reqnroll
├── Tests/
│   └── LoginTests.cs             # Tests tradicionales con NUnit
├── GenesisWebAutomation.csproj   # Archivo del proyecto
├── GlobalUsings.cs               # Usings globales
└── reqnroll.json                 # Configuración de Reqnroll
```

## ⚙️ Instalación y Configuración

### 1. Clonar el repositorio

```bash
git clone <repository-url>
cd Genesis
```

### 2. Restaurar dependencias

```bash
cd GenesisWebAutomation
dotnet restore
```

### 3. Compilar el proyecto

```bash
dotnet build
```

### 4. Configuración

Editar `Config/appsettings.json` según tus necesidades:

```json
{
  "AppSettings": {
    "BaseUrl": "https://uatgenesis.cibergestion.com",
    "LoginUrl": "https://uatgenesis.cibergestion.com/public/sign-in",
    "Browser": "Chrome",
    "Headless": false,
    "ScreenshotOnFailure": true
  },
  "Credentials": {
    "Username": "master5242@yopmail.com",
    "Password": "12345678"
  }
}
```

## 🧪 Ejecución de Tests

### Ejecutar todos los tests

```bash
dotnet test
```

### Ejecutar tests con logs verbosos

```bash
dotnet test --logger "console;verbosity=detailed"
```

### Ejecutar tests por categoría

```bash
# Tests de tipo Smoke
dotnet test --filter "TestCategory=Smoke"

# Tests negativos
dotnet test --filter "TestCategory=Negative"

# Tests de UI
dotnet test --filter "TestCategory=UI"
```

### Ejecutar tests de Reqnroll (BDD)

```bash
# Todos los tests BDD
dotnet test --filter "FullyQualifiedName~LoginStepDefinitions"

# Por tags
dotnet test --filter "Category=smoke"
dotnet test --filter "Category=regression"
```

### Ejecutar solo tests tradicionales (NUnit)

```bash
dotnet test --filter "FullyQualifiedName~LoginTests"
```

## 📊 Reportes

Los screenshots de pruebas fallidas se guardan automáticamente en:
```
GenesisWebAutomation/Screenshots/
```

## 🎯 Características Principales

### 1. Page Object Model (POM)

Cada página de la aplicación tiene su propia clase con:
- Localizadores (locators) privados
- Métodos públicos para interacciones
- Métodos de verificación

Ejemplo:
```csharp
public class LoginPage : BasePage
{
    private By EmailInput => By.Id("email");

    public void EnterEmail(string email)
    {
        SendKeys(EmailInput, email);
    }
}
```

### 2. Tests con NUnit

Tests tradicionales estructurados con:
- Setup y TearDown automáticos
- Categorización por tags
- Descripciones claras
- Assertions con sintaxis fluida

```csharp
[Test]
[Category("Smoke")]
[Description("Verificar login exitoso con credenciales válidas")]
public void VerifySuccessfulLoginWithValidCredentials()
{
    _loginPage.NavigateToLoginPage();
    _loginPage.LoginWithDefaultCredentials();
    Assert.That(_dashboardPage.IsDashboardDisplayed(), Is.True);
}
```

### 3. BDD con Reqnroll

Escenarios en lenguaje natural (Gherkin):

```gherkin
@smoke @positive
Scenario: Login exitoso con credenciales válidas
  Given el usuario está en la página de login
  When el usuario ingresa credenciales válidas
  And hace clic en el botón de Sign In
  Then el usuario debe ser redirigido al dashboard
```

### 4. Gestión de WebDriver

- Soporte multi-navegador (Chrome, Firefox, Edge)
- Configuración de timeouts
- Modo headless
- Screenshots automáticos en fallos
- Gestión automática del ciclo de vida del driver

### 5. Configuración Centralizada

Toda la configuración en `appsettings.json`:
- URLs del ambiente
- Credenciales
- Configuración del navegador
- Timeouts
- Opciones de reporteo

## 🔧 Personalización

### Agregar nuevas páginas

1. Crear una clase en `PageObjects/` que herede de `BasePage`
2. Definir los localizadores como propiedades privadas
3. Implementar métodos públicos para interacciones

```csharp
public class MiNuevaPagina : BasePage
{
    private By MiElemento => By.Id("mi-elemento");

    public MiNuevaPagina(IWebDriver driver) : base(driver) { }

    public void InteractuarConElemento()
    {
        Click(MiElemento);
    }
}
```

### Agregar nuevos tests NUnit

1. Crear clase en `Tests/` que herede de `BaseTest`
2. Inicializar Page Objects en SetUp
3. Escribir métodos de test con atributo `[Test]`

### Agregar nuevos escenarios BDD

1. Crear o editar archivo `.feature` en `Features/`
2. Escribir escenarios en Gherkin
3. Implementar step definitions en `StepDefinitions/`

## 📝 Mejores Prácticas

1. **Localizadores**: Preferir IDs únicos, luego CSS Selectors, XPath como última opción
2. **Esperas**: Usar esperas explícitas (ya implementadas en BasePage)
3. **Independencia**: Cada test debe ser independiente y poder ejecutarse solo
4. **Nombres descriptivos**: Tests y métodos con nombres que expliquen su propósito
5. **DRY**: Reutilizar código en BasePage y Page Objects
6. **Assertions claras**: Mensajes descriptivos en cada assertion

## 🐛 Troubleshooting

### Error: ChromeDriver no encontrado
```bash
dotnet add package Selenium.WebDriver.ChromeDriver
```

### Error: .NET 9 no instalado
Descargar e instalar desde: https://dotnet.microsoft.com/download/dotnet/9.0

### Error: Tests no se ejecutan
Limpiar y reconstruir:
```bash
dotnet clean
dotnet build
dotnet test
```

### Screenshots no se guardan
Verificar que `ScreenshotOnFailure` esté en `true` en `appsettings.json`

## 📚 Recursos Adicionales

- [Selenium Documentation](https://www.selenium.dev/documentation/)
- [NUnit Documentation](https://docs.nunit.org/)
- [Reqnroll Documentation](https://docs.reqnroll.net/)
- [C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)

## 👥 Contribuir

1. Fork el proyecto
2. Crear una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abrir un Pull Request

## 📄 Licencia

Este proyecto es para fines de capacitación y aprendizaje.

---

**Desarrollado para capacitación de automatización de pruebas web nivel intermedio**
