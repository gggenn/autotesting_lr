using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Tests
{
    [TestFixture]
    public class Lab3 : BaseTest
    {
        // Написать 7 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Elements'
        // 3. Выбрать пункт 'Dynamic Properties'
        // 4. Подождать пока текст кнопки 'Color Change' не сменит цвет
        // 5. Обновить страницу
        // 6. Подождать пока кнопка 'Visible After 5 Seconds' не появится
        [Test]
        public void Test7_DynamicProperties()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Elements']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Dynamic Properties']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("dynamic-properties"));

            var colorButton = WaitVisible(By.Id("colorChange"));
            string colorBefore = colorButton.GetCssValue("color");

            wait.Until(d => d.FindElement(By.Id("colorChange"))
                .GetCssValue("color") != colorBefore);

            string colorAfter = Find(By.Id("colorChange")).GetCssValue("color");
            Assert.That(colorAfter, Is.Not.EqualTo(colorBefore));

            driver.Navigate().Refresh();

            var visibleAfter = WaitVisible(By.Id("visibleAfter"));
            Assert.That(visibleAfter.Displayed, Is.True);
            Assert.That(visibleAfter.Text,
                Does.Contain("Visible After 5 Seconds"));
        }

        // Написать 8 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Forms'
        // 3. Выбрать пункт 'Practice Form'
        // 4. Заполнить поля Name
        // 5. Заполнить поле Email валидным значение
        // 6. Выбрать Gender
        // 7. Заполнить поле Mobile валидным значением
        // 8. Заполнить поле Date of Birth
        // 9. Выбрать в поле Subject 3 любых значения
        // 10. Выбрать Hobbies
        // 11. Заполнить Current Addres
        // 12. Выбрать State and City
        // 13. Нажать Submit
        // 14. Проверить что в открывшимся окне есть введенные данные.
        // 15. Нажать Close
        [Test]
        public void Test8_PracticeForm()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Forms']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Practice Form']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("practice-form"));

            string firstName = "Alexander";
            string lastName = "Sokolov";
            string email = "alexander.sokolov@example.com";
            string mobile = "1234567890";
            string address = "Moscow, Tverskaya street 1";

            Type(By.Id("firstName"), firstName);
            Type(By.Id("lastName"), lastName);
            Type(By.Id("userEmail"), email);
            Type(By.Id("userNumber"), mobile);
            Type(By.Id("currentAddress"), address);

            Click(By.XPath("//label[normalize-space()='Male']"));

            Click(By.Id("dateOfBirthInput"));
            var monthSelect = new SelectElement(
                Find(By.CssSelector(".react-datepicker__month-select")));
            monthSelect.SelectByText("March");

            var yearSelect = new SelectElement(
                Find(By.CssSelector(".react-datepicker__year-select")));
            yearSelect.SelectByText("1995");

            Click(By.CssSelector(
                ".react-datepicker__day--015:not(.react-datepicker__day--outside-month)"));

            SelectSubject("English");
            SelectSubject("Physics");
            SelectSubject("History");

            Click(By.XPath("//label[normalize-space()='Sports']"));
            Click(By.XPath("//label[normalize-space()='Reading']"));
            Click(By.XPath("//label[normalize-space()='Music']"));

            Type(By.Id("react-select-3-input"), "NCR");
            Click(By.XPath("//div[normalize-space()='NCR']"));

            Type(By.Id("react-select-4-input"), "Delhi");
            Click(By.XPath("//div[normalize-space()='Delhi']"));

            Click(By.Id("submit"));

            var modal = WaitTextContains(By.CssSelector(".modal-content"), firstName);
            Assert.That(modal.Text, Does.Contain(firstName));
            Assert.That(modal.Text, Does.Contain(lastName));
            Assert.That(modal.Text, Does.Contain(email));
            Assert.That(modal.Text, Does.Contain(mobile));
            Assert.That(modal.Text, Does.Contain("Male"));
            Assert.That(modal.Text, Does.Contain("15 March"));
            Assert.That(modal.Text, Does.Contain("English"));
            Assert.That(modal.Text, Does.Contain(address));

            ClosePracticeFormModal();
        }

        private bool IsPracticeModalDisplayed()
        {
            foreach (var element in driver.FindElements(By.CssSelector(".modal-content")))
            {
                try
                {
                    if (element.Displayed)
                    {
                        return true;
                    }
                }
                catch (Exception)
                {
                }
            }
            return false;
        }

        private void ClosePracticeFormModal()
        {
            new Actions(driver).SendKeys(Keys.Escape).Perform();
            wait.Until(d => !IsPracticeModalDisplayed());
        }

        private void SelectSubject(string subject)
        {
            Type(By.Id("subjectsInput"), subject);
            Click(By.XPath($"//div[normalize-space()='{subject}']"));
        }

        // Написать 9 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Alerts, Frame & Windows'
        // 3. Выбрать пункт 'Browser Windows'
        // 4. Нажать New Tab
        // 5. Переключиться в открывшуюся вкладку
        // 6. Проверить адрес вкладки
        // 7. Вернуться на первоначальную вкладку
        // 8. Нажать New Window
        // 9. Переключиться в открывшуюся вкладку
        // 10. Проверить адрес вкладки
        // 11. Вернуться на первоначальную вкладку
        [Test]
        public void Test9_BrowserWindows()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Alerts, Frame & Windows']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Browser Windows']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("browser-windows"));

            string originalWindow = driver.CurrentWindowHandle;

            Click(By.Id("tabButton"));
            SwitchToNewWindow(new[] { originalWindow });
            Assert.That(driver.Url, Does.Contain("demoqa.com/sample"));

            driver.SwitchTo().Window(originalWindow);

            string[] windowsBefore = new string[driver.WindowHandles.Count];
            driver.WindowHandles.CopyTo(windowsBefore, 0);

            Click(By.Id("windowButton"));
            SwitchToNewWindow(windowsBefore);
            Assert.That(driver.Url, Does.Contain("demoqa.com/sample"));

            driver.SwitchTo().Window(originalWindow);
            wait.Until(d => d.Url.Contains("browser-windows"));
        }

        private void SwitchToNewWindow(string[] knownWindows)
        {
            string newWindow = null;

            wait.Until(d =>
            {
                foreach (string handle in d.WindowHandles)
                {
                    bool isKnown = false;
                    foreach (string known in knownWindows)
                    {
                        if (handle == known)
                        {
                            isKnown = true;
                        }
                    }
                    if (!isKnown)
                    {
                        newWindow = handle;
                        return true;
                    }
                }
                return false;
            });

            driver.SwitchTo().Window(newWindow);
        }
    }
}
