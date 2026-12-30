using System;
using System.Collections.Generic;
using NUnit.Framework;
using OpenQA.Selenium;

namespace Tests
{
    [TestFixture]
    public class Lab4 : BaseTest
    {
        // Написать 10 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Alerts, Frame & Windows'
        // 3. Выбрать пункт 'Alerts'
        // 4. Нажать 1 кнопку Click Me
        // 5. Проверить текст в модальном окне
        // 6. Нажать ОК
        // 7. Нажать 2 кнопку Click Me
        // 8. Проверить текст в модальном окне
        // 9. Нажать ОК
        // 10. Нажать 3 кнопку Click Me
        // 11. Проверить текст в модальном окне
        // 12. Нажать Отмена
        // 13. Нажать 4 кнопку Click Me
        // 14. Ввести текст в модальном окне
        // 15. Нажать ОК
        [Test]
        public void Test10_Alerts()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Alerts, Frame & Windows']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Alerts']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("alerts"));

            Click(By.Id("alertButton"));
            IAlert alert = WaitForAlert();
            Assert.That(alert.Text, Does.Contain("You clicked a button"));
            alert.Accept();

            Click(By.Id("timerAlertButton"));
            IAlert timerAlert = WaitForAlert();
            Assert.That(timerAlert.Text,
                Does.Contain("This alert appeared after 5 seconds"));
            timerAlert.Accept();

            Click(By.Id("confirmButton"));
            IAlert confirm = WaitForAlert();
            Assert.That(confirm.Text, Does.Contain("Do you confirm action?"));
            confirm.Dismiss();

            var confirmResult = WaitTextContains(
                By.Id("confirmResult"), "You selected Cancel");
            Assert.That(confirmResult.Text, Does.Contain("You selected Cancel"));

            
            Click(By.Id("promtButton"));
            IAlert prompt = WaitForAlert();
            Assert.That(prompt.Text, Does.Contain("Please enter your name"));
            prompt.SendKeys("Alexander");
            prompt.Accept();

            var promptResult = WaitTextContains(By.Id("promptResult"), "Alexander");
            Assert.That(promptResult.Text, Does.Contain("Alexander"));
        }

        // Написать 11 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Alerts, Frame & Windows'
        // 3. Выбрать пункт 'Frames'
        // 4. Проверить наличие текста 'This is a sample page' в 1 frame
        // 5. Проверить наличие текста 'This is a sample page' в 2 frame
        [Test]
        public void Test11_Frames()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Alerts, Frame & Windows']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Frames']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("frames"));

            wait.Until(d =>
            {
                var texts = GetFrameBodyTexts();
                int found = 0;
                foreach (string text in texts)
                {
                    if (text.Contains("This is a sample page"))
                    {
                        found++;
                    }
                }
                return found >= 2;
            });
            var frameTexts = GetFrameBodyTexts();

            int sampleFrames = 0;
            foreach (string text in frameTexts)
            {
                if (text.Contains("This is a sample page"))
                {
                    sampleFrames++;
                }
            }

            Assert.That(sampleFrames, Is.GreaterThanOrEqualTo(2),
                "Ожидались два фрейма с текстом 'This is a sample page', найдено: "
                + sampleFrames + " из " + frameTexts.Count + " iframe");
        }

        // Написать 12 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Alerts, Frame & Windows'
        // 3. Выбрать пункт 'Nested Frames'
        // 4. Проверить наличие текста 'Child Iframe' в 1 frame
        // 5. Проверить наличие текста 'Parent frame' в 2 frame
        [Test]
        public void Test12_NestedFrames()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Alerts, Frame & Windows']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Nested Frames']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("nestedframes"));

            int outerIndex = -1;
            wait.Until(d => (outerIndex = FindFrameIndexContaining("Parent frame")) >= 0);
            Assert.That(outerIndex, Is.GreaterThanOrEqualTo(0),
                "Внешний фрейм с текстом 'Parent frame' не найден");

            driver.SwitchTo().Frame(outerIndex);
            string parentText = Find(By.TagName("body")).Text;
            Assert.That(parentText, Does.Contain("Parent frame"));

            int innerIndex = -1;
            wait.Until(d => (innerIndex = FindFrameIndexContaining("Child Iframe", outerIndex)) >= 0);
            Assert.That(innerIndex, Is.GreaterThanOrEqualTo(0),
                "Дочерний фрейм с текстом 'Child Iframe' не найден");

            driver.SwitchTo().Frame(innerIndex);
            string childText = Find(By.TagName("body")).Text;
            Assert.That(childText, Does.Contain("Child Iframe"));

            driver.SwitchTo().DefaultContent();
        }

        private List<string> GetFrameBodyTexts()
        {
            var texts = new List<string>();
            int count = driver.FindElements(By.TagName("iframe")).Count;

            for (int i = 0; i < count; i++)
            {
                string bodyText = "";
                try
                {
                    driver.SwitchTo().Frame(i);
                    bodyText = Find(By.TagName("body")).Text ?? "";
                }
                catch (Exception)
                {
                    // недоступен — пустая строка
                }
                finally
                {
                    try { driver.SwitchTo().DefaultContent(); } catch (Exception) { }
                }
                texts.Add(bodyText);
            }
            return texts;
        }

        private int FindFrameIndexContaining(string expectedText, int restoreOuterIndex = -1)
        {
            int count = driver.FindElements(By.TagName("iframe")).Count;

            for (int i = 0; i < count; i++)
            {
                bool found = false;
                try
                {
                    driver.SwitchTo().Frame(i);
                    string bodyText = Find(By.TagName("body")).Text ?? "";
                    found = bodyText.Contains(expectedText);
                }
                catch (Exception)
                {
                    found = false;
                }
                finally
                {
                    try
                    {
                        driver.SwitchTo().DefaultContent();
                        if (restoreOuterIndex >= 0)
                        {
                            driver.SwitchTo().Frame(restoreOuterIndex);
                        }
                    }
                    catch (Exception) { }
                }

                if (found)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
