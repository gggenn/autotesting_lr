using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Tests
{
    [TestFixture]
    public class Lab1 : BaseTest
    {
        // Написать 1 тест:
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Elements'
        // 3. Выбрать пункт 'Text Box'
        // 4. Заполнить все поля форме валидными значениями
        // 5. Нажать кнопку Submit
        // 6. Проверить что ниже появились введенные данные
        [Test]
        public void Test1_TextBox()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Elements']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));

            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Text Box']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("text-box"));

            string name = "Alexander Sokolov";
            string email = "alexander.sokolov@example.com";
            string currentAddress = "Moscow, Tverskaya street 1";
            string permanentAddress = "Moscow, Arbat street 2";

            Type(By.Id("userName"), name);
            Type(By.Id("userEmail"), email);
            Type(By.Id("currentAddress"), currentAddress);
            Type(By.Id("permanentAddress"), permanentAddress);

            Click(By.Id("submit"));

            var output = WaitVisible(By.Id("output"));
            wait.Until(d => output.Text.Contains(name));

            Assert.That(output.Text, Does.Contain(name));
            Assert.That(output.Text, Does.Contain(email));
            Assert.That(output.Text, Does.Contain(currentAddress));
            Assert.That(output.Text, Does.Contain(permanentAddress));
        }

        // Написать 2 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Elements'
        // 3. Выбрать пункт 'Check Box'
        // 4. Нажать на +
        // 5. Поставить чек боксы на пункты: Notes, Veu, Private
        // 6. Нажать -
        [Test]
        public void Test2_CheckBox()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Elements']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Check Box']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("checkbox"));

            wait.Until(d => IsNodeDisplayed("home"));

            EnsureNodeVisible("notes", "home", "desktop");
            ClickCheckBox("notes");

            EnsureNodeVisible("veu", "home", "documents", "workspace");
            ClickCheckBox("veu");

            EnsureNodeVisible("private", "home", "documents", "office");
            ClickCheckBox("private");

            var result = WaitVisible(By.Id("result"));
            wait.Until(d => result.Text.Contains("notes"));

            string resultText = Find(By.Id("result")).Text;
            Assert.That(resultText, Does.Contain("notes"));
            Assert.That(resultText, Does.Contain("veu"));
            Assert.That(resultText, Does.Contain("private"));
        }

        private string[] NodeTexts(string nodeValue)
        {
            switch (nodeValue)
            {
                case "home": return new[] { "Home" };
                case "desktop": return new[] { "Desktop" };
                case "documents": return new[] { "Documents" };
                case "workspace": return new[] { "WorkSpace", "Workspace" };
                case "office": return new[] { "Office" };
                case "notes": return new[] { "Notes" };
                case "veu": return new[] { "Veu" };
                case "private": return new[] { "Private" };
                default: return new[] { nodeValue };
            }
        }

        private IWebElement FindNodeElement(string nodeValue)
        {
            // rc-tree: подпись — span.rc-tree-title.
            foreach (string text in NodeTexts(nodeValue))
            {
                foreach (var element in driver.FindElements(
                    By.XPath($"//span[contains(@class,'rc-tree-title')][normalize-space()='{text}']")))
                {
                    try
                    {
                        if (element.Displayed)
                        {
                            return element;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            return null;
        }

        private void ClickCheckBox(string nodeValue)
        {
            wait.Until(d => FindNodeElement(nodeValue) != null);

            // rc-tree: чекбокс — span.rc-tree-checkbox с aria-label.
            foreach (string text in NodeTexts(nodeValue))
            {
                var checkboxes = driver.FindElements(By.XPath(
                    $"//span[contains(@class,'rc-tree-checkbox')][@aria-label='Select {text}']"));
                foreach (var checkbox in checkboxes)
                {
                    if (checkbox.Displayed)
                    {
                        ClickElement(checkbox);
                        return;
                    }
                }
            }

            Assert.Fail("Чекбокс узла не найден: " + nodeValue);
        }

        private bool IsNodeDisplayed(string nodeValue)
        {
            return FindNodeElement(nodeValue) != null;
        }

        private IWebElement FindToggleButton(string nodeValue)
        {
            var nodeElement = FindNodeElement(nodeValue);
            if (nodeElement == null)
            {
                return null;
            }

            string[] candidates =
            {
                "ancestor::*[contains(@class,'rc-tree-treenode')][1]/span[contains(@class,'rc-tree-switcher')]"
            };

            foreach (string xpath in candidates)
            {
                foreach (var toggle in nodeElement.FindElements(By.XPath(xpath)))
                {
                    try
                    {
                        if (toggle.Displayed)
                        {
                            return toggle;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            return null;
        }

        private void EnsureNodeVisible(string nodeValue, params string[] ancestors)
        {
            for (int attempt = 0; attempt < 8 && !IsNodeDisplayed(nodeValue); attempt++)
            {
                bool clickedAny = false;

                for (int i = 0; i < ancestors.Length; i++)
                {
                    string ancestor = ancestors[i];
                    string child = (i + 1 < ancestors.Length) ? ancestors[i + 1] : nodeValue;
                    if (IsNodeDisplayed(child))
                    {
                        continue;
                    }

                    var toggle = FindToggleButton(ancestor);
                    if (toggle != null)
                    {
                        ClickElement(toggle);
                        clickedAny = true;
                    }
                }

                if (!clickedAny)
                {
                    break;
                }

                try
                {
                    new WebDriverWait(driver, TimeSpan.FromSeconds(2))
                        .Until(d => IsNodeDisplayed(nodeValue));
                }
                catch (Exception)
                {
                }
            }

            Assert.That(IsNodeDisplayed(nodeValue), Is.True,
                "Узел дерева не появился после раскрытия веток: " + nodeValue
                + " | home=" + IsNodeDisplayed("home")
                + ", desktop=" + IsNodeDisplayed("desktop")
                + ", documents=" + IsNodeDisplayed("documents"));
        }

        // Написать 3 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Elements'
        // 3. Выбрать пункт 'Radio Button'
        // 4. Выбрать Yes
        // 5. Проверить что появилась надпись Yes
        // 6. Выбрать Impressive
        // 7. Проверить что появилась надпись Impressive
        // 8. Проверить что кнопка No недоступна
        [Test]
        public void Test3_RadioButton()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Elements']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Radio Button']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("radio-button"));

            Click(By.XPath("//label[@for='yesRadio']"));
            var result = WaitVisible(By.CssSelector(".text-success"));
            wait.Until(d => result.Text.Contains("Yes"));
            Assert.That(result.Text, Does.Contain("Yes"));

            Click(By.XPath("//label[@for='impressiveRadio']"));
            wait.Until(d => result.Text.Contains("Impressive"));
            Assert.That(result.Text, Does.Contain("Impressive"));

            var noRadio = Find(By.Id("noRadio"));
            Assert.That(noRadio.Enabled, Is.False);
            Assert.That(noRadio.GetAttribute("disabled"), Is.Not.Null);
        }
    }
}
