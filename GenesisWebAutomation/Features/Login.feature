@login @regression
Feature: Login
  Como usuario de Genesis
  Quiero poder iniciar sesión en la aplicación
  Para acceder a las funcionalidades del sistema

  Background:
    Given el usuario está en la página de login

  @smoke @positive
  Scenario: Login exitoso con credenciales válidas
    When el usuario ingresa credenciales válidas
    And hace clic en el botón de Sign In
    Then el usuario debe ser redirigido al dashboard
    And la URL no debe contener "sign-in"

  @negative
  Scenario: Login fallido con credenciales inválidas
    When el usuario ingresa el email "invalid@email.com"
    And el usuario ingresa el password "wrongpassword"
    And hace clic en el botón de Sign In
    Then el usuario debe permanecer en la página de login
    And la URL debe contener "sign-in"

  @negative
  Scenario: Login fallido con email vacío
    When el usuario ingresa el email ""
    And el usuario ingresa el password "12345678"
    And hace clic en el botón de Sign In
    Then el usuario debe permanecer en la página de login

  @negative
  Scenario: Login fallido con password vacío
    When el usuario ingresa el email "master5242@yopmail.com"
    And el usuario ingresa el password ""
    And hace clic en el botón de Sign In
    Then el usuario debe permanecer en la página de login

  @ui
  Scenario: Verificar elementos de la página de login
    Then el formulario de login debe estar visible
    And el campo de email debe estar visible
    And el campo de password debe estar visible
    And el botón de Sign In debe estar visible
    And el link de Forgot Password debe estar visible

  @positive @datadriven
  Scenario Outline: Login con diferentes credenciales
    When el usuario ingresa el email "<email>"
    And el usuario ingresa el password "<password>"
    And hace clic en el botón de Sign In
    Then el resultado del login debe ser "<resultado>"

    Examples:
      | email                    | password  | resultado |
      | master5242@yopmail.com   | 12345678  | exitoso   |
      | invalid@email.com        | wrong123  | fallido   |
      | test@test.com            | test123   | fallido   |
