using System;
using NUnit.Framework;
using OpenQA.Selenium;

namespace Tests
{
    [TestFixture]
    public class Lab5 : BaseTest
    {
        // Написать 13 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Alerts, Frame & Windows'
        // 3. Выбрать пункт 'Modal Dialogs'
        // 4. Нажать Small Modal
        // 5. В открывшемся окне сверить заголовок
        // 6. В открывшемся окне сверить основной текст
        // 7. Нажать Close
        [Test]
        public void Test13_ModalDialogs()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Alerts, Frame & Windows']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Modal Dialogs']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("modal-dialogs"));

            Click(By.Id("showSmallModal"));

            var title = WaitVisible(By.Id("example-modal-sizes-title-sm"));
            Assert.That(title.Text.Trim(), Is.EqualTo("Small Modal"));

            var body = WaitTextContains(
                By.CssSelector(".modal-body"), "small modal");
            Assert.That(body.Text, Does.Contain("small modal"));

            Click(By.XPath("//div[contains(@class,'modal-content')]//button[normalize-space()='Close']"));
            wait.Until(d => d.FindElements(By.Id("example-modal-sizes-title-sm")).Count == 0
                            || !d.FindElement(By.Id("example-modal-sizes-title-sm")).Displayed);
        }

        // Написать 14 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Widgets'
        // 3. Выбрать пункт 'Accordian'
        // 4. Раскрыть аккордион 'What is Lorem Ipsum?'
        // 5. Проверить наличие текста
        // 6. Раскрыть аккордион 'Where does it come from?'
        // 7. Проверить наличие текста
        // 8. Раскрыть аккордион 'Why do we use it?'
        // 9. Проверить наличие текста
        [Test]
        public void Test14_Accordian()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Widgets']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Accordian']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("accordian"));

            var firstText = OpenAccordion(
                "What is Lorem Ipsum?", "dummy text of the printing");
            Assert.That(firstText.Text, Does.Contain("dummy text"));

            var secondText = OpenAccordion(
                "Where does it come from?", "not simply random text");
            Assert.That(secondText.Text, Does.Contain("random text"));

            var thirdText = OpenAccordion(
                "Why do we use it?", "long established fact");
            Assert.That(thirdText.Text, Does.Contain("long established fact"));
        }

        private IWebElement OpenAccordion(string headingText, string contentSubstring)
        {
            var contentBy = By.XPath($"//p[contains(.,'{contentSubstring}')]");

            foreach (var paragraph in driver.FindElements(contentBy))
            {
                if (paragraph.Displayed)
                {
                    return paragraph;
                }
            }

            foreach (var heading in driver.FindElements(
                By.XPath($"//button[normalize-space()='{headingText}']")))
            {
                if (heading.Displayed)
                {
                    ClickElement(heading);
                    break;
                }
            }

            return WaitTextContains(contentBy, contentSubstring);
        }

        // Написать 15 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Widgets'
        // 3. Выбрать пункт 'Auto Complete'
        // 4. В поле 'Type multiple color names' выбрать значения: Black, Red, Magenta
        // 5. В поле 'Type single color name' выбрать значения: Black
        // 5. В поле 'Type single color name' заменить значения на Red
        [Test]
        public void Test15_AutoComplete()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Widgets']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Auto Complete']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("auto-complete"));

            SelectColorFromMultiple("Black");
            SelectColorFromMultiple("Red");
            SelectColorFromMultiple("Magenta");

            SelectColorInSingle("Black");
            Assert.That(IsSingleColorSelected("Black"), Is.True,
                "В одиночном поле должна быть выбрана фишка Black");

            SelectColorInSingle("Red");
            Assert.That(IsSingleColorSelected("Red"), Is.True,
                "В одиночном поле должна быть выбрана фишка Red");
            Assert.That(IsSingleColorSelected("Black"), Is.False,
                "Старая фишка Black в одиночном поле должна быть заменена");
        }

        private void SelectColorInSingle(string color)
        {
            TypeIntoSingleInput(color);
            Click(By.XPath($"//div[contains(@id,'option')][normalize-space()='{color}']"));
            wait.Until(d => IsSingleColorSelected(color));
        }

        // Текст в React-поле ставим через JS-сеттер и событие input
        private void TypeIntoSingleInput(string text)
        {
            var inputs = driver.FindElements(By.Id("autoCompleteSingleInput"));
            Assert.That(inputs.Count, Is.GreaterThan(0), "Не найдено поле autoCompleteSingleInput");
            var input = inputs[0];

            ScrollIntoView(input);
            ClickElement(input);

            string script =
                "var input = arguments[0];" +
                "input.focus();" +
                "var setter = Object.getOwnPropertyDescriptor(" +
                "window.HTMLInputElement.prototype, 'value').set;" +
                "setter.call(input, arguments[1]);" +
                "input.dispatchEvent(new Event('input', {bubbles: true}));" +
                "input.dispatchEvent(new Event('change', {bubbles: true}));";

            ((IJavaScriptExecutor)driver).ExecuteScript(script, input, text);
        }

        private bool IsSingleColorSelected(string color)
        {
            var inputs = driver.FindElements(By.Id("autoCompleteSingleInput"));
            if (inputs.Count == 0)
            {
                return false;
            }
            var input = inputs[0];
            string xpath = $"ancestor::*[contains(@class,'control')][1]//*[normalize-space()='{color}']";
            foreach (var chip in input.FindElements(By.XPath(xpath)))
            {
                try
                {
                    if (chip.Displayed)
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

        private void SelectColorFromMultiple(string color)
        {
            Type(By.Id("autoCompleteMultipleInput"), color);
            Click(By.XPath($"//div[contains(@id,'option')][normalize-space()='{color}']"));
            WaitVisible(By.XPath($"//div[normalize-space()='{color}']"));
        }
    }
}
