@login @locked_out
Feature: Locked Out User Login
    Як заблокований користувач (locked_out_user),
    Я хочу спробувати увійти на сайт,
    Щоб переконатися, що система правильно блокує мене 
    і відображає відповідне повідомлення про помилку.

Scenario: Failed Login - Locked Out User
    Given Я відкриваю сторінку входу "https://www.saucedemo.com/"
    When Я вводжу ім'я користувача "locked_out_user"
    And Я вводжу пароль "secret_sauce"
    And Я натискаю кнопку "Login"
    Then Я повинен побачити повідомлення про помилку, що містить текст "Epic sadface: Sorry, this user has been locked out."
    And Я залишаюся на сторінці входу