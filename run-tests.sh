#!/bin/bash

# Script para ejecutar tests de Genesis Web Automation
# Uso: ./run-tests.sh [opcion]
# Opciones:
#   all       - Ejecutar todos los tests (default)
#   smoke     - Ejecutar solo tests de smoke
#   negative  - Ejecutar solo tests negativos
#   bdd       - Ejecutar solo tests BDD (Reqnroll)
#   nunit     - Ejecutar solo tests NUnit tradicionales

echo "=== Genesis Web Automation Test Runner ==="
echo ""

# Ir al directorio del proyecto
cd GenesisWebAutomation

# Limpiar y compilar
echo "Limpiando y compilando proyecto..."
dotnet clean > /dev/null 2>&1
dotnet build

if [ $? -ne 0 ]; then
    echo "❌ Error en la compilación"
    exit 1
fi

echo "✅ Compilación exitosa"
echo ""

# Determinar qué tests ejecutar
FILTER=""
case "${1:-all}" in
    smoke)
        echo "Ejecutando tests de SMOKE..."
        FILTER="--filter TestCategory=Smoke"
        ;;
    negative)
        echo "Ejecutando tests NEGATIVOS..."
        FILTER="--filter TestCategory=Negative"
        ;;
    bdd)
        echo "Ejecutando tests BDD (Reqnroll)..."
        FILTER="--filter FullyQualifiedName~LoginStepDefinitions"
        ;;
    nunit)
        echo "Ejecutando tests NUnit..."
        FILTER="--filter FullyQualifiedName~LoginTests"
        ;;
    all|*)
        echo "Ejecutando TODOS los tests..."
        FILTER=""
        ;;
esac

# Ejecutar tests
dotnet test $FILTER --logger "console;verbosity=normal"

# Mostrar resultado
if [ $? -eq 0 ]; then
    echo ""
    echo "✅ Tests completados exitosamente"
else
    echo ""
    echo "❌ Algunos tests fallaron"
    exit 1
fi
