@echo off
REM Script para ejecutar tests de Genesis Web Automation en Windows
REM Uso: run-tests.bat [opcion]
REM Opciones:
REM   all       - Ejecutar todos los tests (default)
REM   smoke     - Ejecutar solo tests de smoke
REM   negative  - Ejecutar solo tests negativos
REM   bdd       - Ejecutar solo tests BDD (Reqnroll)
REM   nunit     - Ejecutar solo tests NUnit tradicionales

echo === Genesis Web Automation Test Runner ===
echo.

cd GenesisWebAutomation

echo Limpiando y compilando proyecto...
dotnet clean >nul 2>&1
dotnet build

if %ERRORLEVEL% NEQ 0 (
    echo X Error en la compilacion
    exit /b 1
)

echo + Compilacion exitosa
echo.

set FILTER=
if "%1"=="smoke" (
    echo Ejecutando tests de SMOKE...
    set FILTER=--filter TestCategory=Smoke
) else if "%1"=="negative" (
    echo Ejecutando tests NEGATIVOS...
    set FILTER=--filter TestCategory=Negative
) else if "%1"=="bdd" (
    echo Ejecutando tests BDD (Reqnroll^)...
    set FILTER=--filter FullyQualifiedName~LoginStepDefinitions
) else if "%1"=="nunit" (
    echo Ejecutando tests NUnit...
    set FILTER=--filter FullyQualifiedName~LoginTests
) else (
    echo Ejecutando TODOS los tests...
)

dotnet test %FILTER% --logger "console;verbosity=normal"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo + Tests completados exitosamente
) else (
    echo.
    echo X Algunos tests fallaron
    exit /b 1
)
