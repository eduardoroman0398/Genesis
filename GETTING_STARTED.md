# Guía de Inicio Rápido - Genesis Web Automation

Esta guía te ayudará a poner en marcha el proyecto de automatización rápidamente.

## 🚀 Inicio Rápido (5 minutos)

### 1. Verificar requisitos

```bash
# Verificar .NET 9
dotnet --version
# Debe mostrar: 9.x.x
```

Si no tienes .NET 9, descárgalo de: https://dotnet.microsoft.com/download/dotnet/9.0

### 2. Clonar y configurar

```bash
# Clonar el repositorio
git clone <repository-url>
cd Genesis

# Restaurar dependencias
cd GenesisWebAutomation
dotnet restore
```

### 3. Compilar el proyecto

```bash
dotnet build
```

### 4. Ejecutar tu primer test

```bash
# Ejecutar tests de smoke (los más básicos)
dotnet test --filter "TestCategory=Smoke"
```

## 📝 Primeros Pasos para la Capacitación

### Opción A: Ejecutar Tests Existentes

1. **Tests de Smoke** (recomendado para empezar):
   ```bash
   dotnet test --filter "TestCategory=Smoke"
   ```

2. **Ver todos los tests disponibles**:
   ```bash
   dotnet test --list-tests
   ```

3. **Ejecutar un test específico**:
   ```bash
   dotnet test --filter "Name=VerifyLoginPageIsDisplayed"
   ```

### Opción B: Usar Scripts Incluidos

**En Linux/Mac**:
```bash
./run-tests.sh smoke      # Tests de smoke
./run-tests.sh negative   # Tests negativos
./run-tests.sh bdd        # Tests BDD
./run-tests.sh all        # Todos los tests
```

**En Windows**:
```cmd
run-tests.bat smoke      REM Tests de smoke
run-tests.bat negative   REM Tests negativos
run-tests.bat bdd        REM Tests BDD
run-tests.bat all        REM Todos los tests
```

## 🎓 Ejercicios de Capacitación

### Nivel 1: Familiarización (Principiante)

1. **Ejecutar y observar** los tests existentes
2. **Modificar** el archivo `appsettings.json` para cambiar el navegador a headless
3. **Revisar** los Page Objects en `PageObjects/LoginPage.cs`
4. **Analizar** cómo funciona el patrón POM

### Nivel 2: Modificación (Intermedio)

1. **Agregar un nuevo localizador** en `LoginPage.cs`
2. **Crear un nuevo test** en `LoginTests.cs` para verificar el título de la página
3. **Modificar un escenario** BDD en `Features/Login.feature`
4. **Implementar el step definition** correspondiente

### Nivel 3: Creación (Intermedio-Avanzado)

1. **Crear un nuevo Page Object** para otra página de la aplicación
2. **Escribir tests completos** para esa nueva página
3. **Crear un nuevo feature file** con escenarios BDD
4. **Implementar todas las step definitions** necesarias

## 🔍 Explorar el Proyecto

### Archivos Clave para Revisar

1. **BasePage.cs** (`Core/BasePage.cs`)
   - Métodos reutilizables para todos los Page Objects
   - Esperas explícitas
   - Interacciones comunes

2. **LoginPage.cs** (`PageObjects/LoginPage.cs`)
   - Ejemplo de implementación de Page Object
   - Localizadores y métodos de acción

3. **LoginTests.cs** (`Tests/LoginTests.cs`)
   - Ejemplos de tests con NUnit
   - Estructura AAA (Arrange-Act-Assert)

4. **Login.feature** (`Features/Login.feature`)
   - Ejemplos de escenarios BDD en Gherkin
   - Diferentes tipos de tests (positivos, negativos, data-driven)

5. **LoginStepDefinitions.cs** (`StepDefinitions/LoginStepDefinitions.cs`)
   - Implementación de pasos BDD
   - Conexión entre Gherkin y código C#

## 🎯 Tareas Sugeridas para Práctica

### Tarea 1: Agregar Validación
**Objetivo**: Agregar un test que valide el placeholder del campo email

```csharp
[Test]
public void VerifyEmailPlaceholder()
{
    // Tu código aquí
}
```

### Tarea 2: Test Data-Driven
**Objetivo**: Crear un test que pruebe login con múltiples usuarios

```csharp
[TestCase("user1@test.com", "pass1")]
[TestCase("user2@test.com", "pass2")]
public void LoginWithMultipleUsers(string email, string password)
{
    // Tu código aquí
}
```

### Tarea 3: Nuevo Escenario BDD
**Objetivo**: Agregar un escenario que verifique el mensaje de error

```gherkin
Scenario: Verificar mensaje de error con credenciales incorrectas
  Given el usuario está en la página de login
  When el usuario ingresa credenciales incorrectas
  Then debe mostrarse un mensaje de error
  And el mensaje debe contener "credenciales inválidas"
```

## 📚 Recursos de Aprendizaje

### Conceptos Importantes

1. **Page Object Model (POM)**
   - Separación de la lógica de test y la interacción con UI
   - Un Page Object por cada página de la aplicación
   - Localizadores privados, métodos públicos

2. **AAA Pattern** (Arrange-Act-Assert)
   - **Arrange**: Preparar el test (navegar, inicializar)
   - **Act**: Ejecutar la acción a probar
   - **Assert**: Verificar el resultado

3. **BDD** (Behavior-Driven Development)
   - Escenarios en lenguaje natural (Gherkin)
   - Colaboración entre técnicos y no técnicos
   - Given-When-Then structure

### Comandos Útiles

```bash
# Limpiar builds anteriores
dotnet clean

# Compilar sin ejecutar
dotnet build

# Ejecutar con logs detallados
dotnet test --logger "console;verbosity=detailed"

# Ejecutar y generar reporte de cobertura
dotnet test --collect:"XPlat Code Coverage"

# Ver información del proyecto
dotnet list package
```

## ❓ Troubleshooting Común

### El navegador no se abre
- Verificar que Chrome esté instalado
- Verificar que la versión de ChromeDriver sea compatible

### Tests fallan inmediatamente
- Verificar que la URL en `appsettings.json` sea correcta
- Verificar conexión a internet
- Revisar que las credenciales sean válidas

### Error de compilación
```bash
dotnet clean
dotnet restore
dotnet build
```

## 📞 Siguiente Paso

Una vez que hayas ejecutado los tests existentes exitosamente, puedes:

1. Revisar el archivo `README.md` para información más detallada
2. Explorar los archivos de código para entender la estructura
3. Comenzar con los ejercicios de nivel 1
4. Experimentar modificando tests existentes

---

**¡Éxito en tu capacitación de automatización web! 🚀**
