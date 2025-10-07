using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;
using SauceDemoTests.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SauceDemoTests.StepDefinitions
{
    [Binding]
    public class LoginSteps : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly LoginPage _loginPage;

        // SpecFlow використовує контейнер залежностей для об'єктів
        // IDisposable дозволяє закрити браузер після тесту
        public LoginSteps()
        {
            // Налаштування та запуск Chrome WebDriver
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _loginPage = new LoginPage(_driver);
        }

        [Given(@"Я відкриваю сторінку входу ""(.*)""")]
        public void GivenIOpenTheLoginPage(string url)
        {
            _loginPage.NavigateToLoginPage();
        }

        [When(@"Я вводжу ім'я користувача ""(.*)""")]
        public void WhenIEnterUsername(string username)
        {
            _loginPage.EnterUsername(username);
        }

        [When(@"Я вводжу пароль ""(.*)""")]
        public void WhenIEnterPassword(string password)
        {
            _loginPage.EnterPassword(password);
        }

        [When(@"Я натискаю кнопку ""(.*)""")]
        public void WhenIClickTheButton(string buttonName)
        {
            _loginPage.ClickLogin();
        }

        [Then(@"Я повинен побачити повідомлення про помилку, що містить текст ""(.*)""")]
        public void ThenIShouldSeeAnErrorMessageContainingTheText(string expectedErrorText)
        {
            string actualErrorText = _loginPage.GetErrorMessageText();

            // Перевірка: чи повідомлення про помилку містить очікуваний текст
            Assert.IsTrue(actualErrorText.Contains(expectedErrorText),
                $"Очікувалося повідомлення: '{expectedErrorText}', але отримано: '{actualErrorText}'");
        }

        [Then(@"Я залишаюся на сторінці входу")]
        public void ThenIAmStillOnTheLoginPage()
        {
            string expectedUrl = "https://www.saucedemo.com/";
            string actualUrl = _loginPage.GetCurrentUrl();

            // Перевірка: URL не змінився
            Assert.AreEqual(expectedUrl, actualUrl,
                "Користувач не залишився на сторінці входу. Відбулося перенаправлення.");
        }

        // Метод для закриття браузера після кожного сценарію
        public void Dispose()
        {
            //if (_driver != null)
            //{
            //    _driver.Quit();
            //}
        }
    }
}