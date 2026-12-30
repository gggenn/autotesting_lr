using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Tests
{
    [TestFixture]
    public class Lab6 : BaseTest
    {
        // Написать 16 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Widgets'
        // 3. Выбрать пункт 'Date Picker'
        // 4. В поле 'Select Date' выбрать 1 декабря 2023 годя
        // 5. В поле 'Date And Time' 2 ноября 2022 года 20:00
        [Test]
        public void Test16_DatePicker()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Widgets']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Date Picker']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("date-picker"));

            SelectMonthAndYear("datePickerMonthYearInput", "December", "2023");
            ClickFirstVisible(By.CssSelector(
                ".react-datepicker__day--001:not(.react-datepicker__day--outside-month)"));

            wait.Until(d => d.FindElement(By.Id("datePickerMonthYearInput"))
                .GetAttribute("value").Contains("12/01/2023"));
            Assert.That(Find(By.Id("datePickerMonthYearInput")).GetAttribute("value"),
                Does.Contain("12/01/2023"));

            SelectMonthAndYear("dateAndTimePickerInput", "November", "2022");
            ClickFirstVisible(By.CssSelector(
                ".react-datepicker__day--002:not(.react-datepicker__day--outside-month)"));

            ClickFirstVisible(By.XPath(
                "//li[contains(@class,'react-datepicker__time-list-item')"
                + " and (normalize-space()='20:00' or normalize-space()='8:00 PM')]"));

            wait.Until(d =>
            {
                string value = d.FindElement(By.Id("dateAndTimePickerInput"))
                    .GetAttribute("value") ?? "";
                return value.Contains("November 2, 2022")
                    && (value.Contains("8:00 PM") || value.Contains("20:00"));
            });

            string dateTimeValue = Find(By.Id("dateAndTimePickerInput")).GetAttribute("value");
            Assert.That(dateTimeValue, Does.Contain("November 2, 2022"));
            Assert.That(dateTimeValue,
                Does.Contain("8:00 PM").Or.Contain("20:00"));
        }

        private bool IsAnyDisplayed(By by)
        {
            foreach (var element in driver.FindElements(by))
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

        private IWebElement WaitVisibleAny(By by)
        {
            return wait.Until(d =>
            {
                foreach (var element in d.FindElements(by))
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
                return null;
            });
        }

        private void ClickFirstVisible(By by)
        {
            ClickElement(WaitVisibleAny(by));
        }

        private void SelectMonthAndYear(string inputId, string month, string year)
        {
            var monthBy = By.CssSelector(".react-datepicker__month-select");

            Click(By.Id(inputId));

            bool hasMonthSelect = false;
            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(3))
                    .Until(d => IsAnyDisplayed(monthBy));
                hasMonthSelect = true;
            }
            catch (Exception)
            {
            }

            if (hasMonthSelect)
            {
                var monthSelect = new SelectElement(WaitVisibleAny(monthBy));
                monthSelect.SelectByText(month);

                var yearSelect = new SelectElement(
                    WaitVisibleAny(By.CssSelector(".react-datepicker__year-select")));
                yearSelect.SelectByText(year);
                return;
            }

            
            SelectMonthAndYearViaReadView(month, year);
        }

        private void SelectMonthAndYearViaReadView(string month, string year)
        {
            ClickFirstVisible(By.XPath(
                "//span[contains(@class,'react-datepicker__month-read-view--selected-month')]"));
            ClickFirstVisible(By.XPath(
                $"//div[contains(@class,'react-datepicker__month-option')][normalize-space()='{month}']"));

            ClickFirstVisible(By.XPath(
                "//span[contains(@class,'react-datepicker__year-read-view--selected-year')]"));
            ClickFirstVisible(By.XPath(
                $"//div[contains(@class,'react-datepicker__year-option')][normalize-space()='{year}']"));
        }

        // Написать 17 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Widgets'
        // 3. Выбрать пункт 'Slider'
        // 4. Сдвинуть слайдер на значение 50
        // 5. Проверить что в окне справа значение 50
        [Test]
        public void Test17_Slider()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Widgets']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Slider']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("slider"));

            var slider = WaitVisible(By.XPath("//input[@type='range']"));
            ScrollIntoView(slider);

            string script =
                "var input = arguments[0];" +
                "var setter = Object.getOwnPropertyDescriptor(" +
                "window.HTMLInputElement.prototype, 'value').set;" +
                "setter.call(input, arguments[1]);" +
                "input.dispatchEvent(new Event('input', {bubbles: true}));" +
                "input.dispatchEvent(new Event('change', {bubbles: true}));";

            ((IJavaScriptExecutor)driver).ExecuteScript(script, slider, "50");

            wait.Until(d => d.FindElement(By.Id("sliderValue"))
                .GetAttribute("value") == "50");
            Assert.That(Find(By.Id("sliderValue")).GetAttribute("value"),
                Is.EqualTo("50"));
        }

        // Написать 18 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Widgets'
        // 3. Выбрать пункт 'Tabs'
        // 4. Открыть вкладку What
        // 5. Проверить что на ней есть текст
        // 6. Открыть вкладку Origin
        // 7. Проверить что на ней есть текст
        // 8. Открыть вкладку Use
        // 9. Проверить что на ней есть текст
        // 10. Проверить что вкладка More недоступна
        [Test]
        public void Test18_Tabs()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Widgets']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Tabs']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("tabs"));

            Click(By.Id("demo-tab-what"));
            var whatPane = WaitVisible(By.Id("demo-tabpane-what"));
            Assert.That(whatPane.Text, Does.Contain("Lorem Ipsum"));

            Click(By.Id("demo-tab-origin"));
            var originPane = WaitVisible(By.Id("demo-tabpane-origin"));
            Assert.That(originPane.Text, Does.Contain("Lorem Ipsum"));

            Click(By.Id("demo-tab-use"));
            var usePane = WaitVisible(By.Id("demo-tabpane-use"));
            Assert.That(usePane.Text, Does.Contain("Lorem Ipsum"));

            var moreTab = Find(By.Id("demo-tab-more"));
            Assert.That(moreTab.GetAttribute("class"), Does.Contain("disabled"));
        }
    }
}
