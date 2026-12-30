using System;
using NUnit.Framework;
using OpenQA.Selenium;

namespace Tests
{
    [TestFixture]
    public class Lab8 : BaseTest
    {
        // Написать 22 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Book Store Application'
        // 3. Выбрать пункт 'Login'
        // 4. Ввести UserName
        // 5. Ввести Password
        // 6. Нажать Login
        // 7. Проверить что появилась надпись Invalid username or password!
        // 8. Нажать NewUser
        // 9. Заполнить First Name
        // 10. Заполнить Last Name
        // 11. Заполнить UserName
        // 12. Заполнить Password 1 символом
        // 13. Нажать Register
        // 14. Проверить что появилась надпись Please verify reCaptcha to register!
        // 15. Поставить чек бокс I`m not a robot
        // 16. Нажать Register
        // 17. Проверить что появилась надпись Passwords must have at least one non alphanumeric character, one digit ('0'-'9'), one uppercase ('A'-'Z'), one lowercase ('a'-'z'), one special character and Password must be eight characters or longer.
        // 18. Заполнить Password валидным значением
        // 19. Поставить чек бокс I`m not a robot
        // 20. Нажать Register
        // 21. В модальном окне нажать ОК
        [Test]
        public void Test22_RegisterUser()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Book Store Application']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Login']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("login"));

            Type(By.Id("userName"), "unknown_user_12345");
            Type(By.Id("password"), "Wrong1!");
            Click(By.Id("login"));

            WaitPageSourceContains("Invalid username or password!");

            Click(By.Id("newUser"));

            string newUserName = "user" + DateTime.Now.Ticks;
            
            Type(RegisterInput("First Name"), "Alexander");
            Type(RegisterInput("Last Name"), "Sokolov");
            Type(RegisterInput("UserName"), newUserName);

            Type(RegisterInput("Password"), "1");
            ClickRegister();

            // 14. Надпись про капчу — конечная проверка теста.
            WaitPageSourceContains("Please verify reCaptcha to register!");
            TestContext.WriteLine(
                "ПОМЕТКА: капчи на сайте нет (галочки не существует), " +
                "поэтому дальше — шаги 15-21 — проверить не получается. " +
                "Тест проверен до надписи про капчу.");
        }

        private By RegisterInput(string placeholder)
        {
            return By.XPath($"//input[@placeholder='{placeholder}']");
        }

        private void ClickRegister()
        {
            Click(By.XPath("//button[normalize-space()='Register']"));
        }

        private void WaitPageSourceContains(string text)
        {
            wait.Until(d => d.PageSource.Contains(text));
            Assert.That(driver.PageSource, Does.Contain(text));
        }

    }
}
