using System;
using System.IO;
using NUnit.Framework;
using OpenQA.Selenium;

namespace Tests
{
    [TestFixture]
    public class Lab2 : BaseTest
    {
        // Написать 4 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Elements'
        // 3. Выбрать пункт 'Buttons'
        // 4. Нажать на кнопку Click Me
        // 5. Проверить что появилась надпись You have done a dynamic click
        // 6. Сделать двойной клик на кнопку Double Click Me
        // 7. Проверить что появилась надпись You have done a double click
        // 8. Сделать клик правой кнопкой кнопку Right Click Me
        // 9. Проверить что появилась надпись You have done a right click
        [Test]
        public void Test4_Buttons()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Elements']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Buttons']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("buttons"));

            Click(By.XPath("//button[normalize-space()='Click Me']"));
            var dynamicMessage = WaitTextContains(
                By.Id("dynamicClickMessage"), "You have done a dynamic click");
            Assert.That(dynamicMessage.Text,
                Does.Contain("You have done a dynamic click"));

            DoubleClick(By.Id("doubleClickBtn"));
            var doubleMessage = WaitTextContains(
                By.Id("doubleClickMessage"), "You have done a double click");
            Assert.That(doubleMessage.Text,
                Does.Contain("You have done a double click"));

            RightClick(By.Id("rightClickBtn"));
            var rightMessage = WaitTextContains(
                By.Id("rightClickMessage"), "You have done a right click");
            Assert.That(rightMessage.Text,
                Does.Contain("You have done a right click"));
        }

        // Написать 5 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Elements'
        // 3. Выбрать пункт 'Links'
        // 4. Нажать на кнопку Home
        // 5. Переключиться на открывшееся окно
        // 6. Проверить адрес открывшегося окна
        // 7. Переключиться на первое окно
        // 8. Нажать Moved
        // 9. Проверить что появилась надпись Link has responded with staus 301 and status text Moved Permanently
        [Test]
        public void Test5_Links()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Elements']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Links']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("links"));

            string firstWindow = driver.CurrentWindowHandle;

            Click(By.Id("simpleLink"));
            wait.Until(d => d.WindowHandles.Count > 1);

            foreach (string handle in driver.WindowHandles)
            {
                if (handle != firstWindow)
                {
                    driver.SwitchTo().Window(handle);
                }
            }

            wait.Until(d => d.Url.Contains("demoqa.com"));
            Assert.That(driver.Url, Does.Contain("demoqa.com"));

            driver.SwitchTo().Window(firstWindow);
            wait.Until(d => d.Url.Contains("/links"));

            Click(By.Id("moved"));

            var response = WaitTextContains(
                By.XPath("//p[.//b[normalize-space()='301']]"), "301");

            Assert.That(response.Text,
                Does.Contain("301 and status text Moved Permanently"));
        }

        // Написать 6 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Elements'
        // 3. Выбрать пункт 'Upload and Download'
        // 4. Загрузить файл
        // 5. Проверить в поле с именем файла его имя
        // 6. Проверить в поле с полным именем директории имя всего пути
        [Test]
        public void Test6_UploadAndDownload()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Elements']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Upload and Download']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("upload-download"));

            string filePath = Path.Combine(AppContext.BaseDirectory, "testfile.txt");
            Assert.That(File.Exists(filePath), Is.True,
                "Файл для загрузки не найден: " + filePath);

            wait.Until(d => d.FindElements(By.Id("uploadFile")).Count > 0);
            driver.FindElement(By.Id("uploadFile")).SendKeys(filePath);

            var uploaded = WaitTextContains(By.Id("uploadedFilePath"), "testfile.txt");
            Assert.That(uploaded.Text, Does.Contain("testfile.txt"));
            Assert.That(uploaded.Text, Does.Contain("fakepath"),
                "В поле должен быть путь C:\\fakepath\\testfile.txt: " + uploaded.Text);
        }
    }
}
