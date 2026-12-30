using System;
using System.Collections.Generic;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Tests
{
    [TestFixture]
    public class Lab7 : BaseTest
    {
        // Написать 19 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Widgets'
        // 3. Выбрать пункт 'Select Menu'
        // 4. В поле 'Select Value' выбрать 'A root option'
        // 5. В поле 'Select One' выбрать 'Ms.'
        // 6. В поле 'Old Style Select Menu' выбрать 'Black'
        // 7. В поле 'Multiselect drop down' выбрать: Black, Red
        // 8. В поле 'Standard multi select' выбрать 'Opel'
        [Test]
        public void Test19_SelectMenu()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Widgets']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Select Menu']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("select-menu"));

            Type(InputAfterLabel("Select Value"), "A root option");
            Click(By.XPath("//div[contains(@id,'option')][normalize-space()='A root option']"));

            Type(InputAfterLabel("Select One"), "Ms.");
            Click(By.XPath("//div[contains(@id,'option')][normalize-space()='Ms.']"));

            var oldSelect = new SelectElement(Find(By.XPath(
                "//select[.//option[normalize-space()='Black']]")));
            oldSelect.SelectByText("Black");

            Type(InputAfterLabel("Multiselect drop down"), "Black");
            Click(By.XPath("//div[contains(@id,'option')][normalize-space()='Black']"));

            Type(InputAfterLabel("Multiselect drop down"), "Red");
            Click(By.XPath("//div[contains(@id,'option')][normalize-space()='Red']"));

            var carsSelect = new SelectElement(Find(By.XPath(
                "//select[.//option[normalize-space()='Opel']]")));
            carsSelect.SelectByText("Opel");

            Assert.That(IsTextNearInput(InputAfterLabel("Select One"), "Ms."), Is.True,
                "В поле Select One должно быть выбрано Ms.");
            Assert.That(oldSelect.SelectedOption.Text, Is.EqualTo("Black"));

            var selectedCars = new List<string>();
            
            foreach (var option in carsSelect.AllSelectedOptions)
            {
                selectedCars.Add(option.Text);
            }
            Assert.That(selectedCars, Does.Contain("Opel"));
        }

        private By InputAfterLabel(string labelText)
        {
            return By.XPath($"(//*[normalize-space()='{labelText}']/following::input[1])");
        }

        private bool IsTextNearInput(By inputBy, string text)
        {
            var input = Find(inputBy);
            string xpath = $"ancestor::*[contains(@class,'control')][1]//*[normalize-space()='{text}']";
            foreach (var element in input.FindElements(By.XPath(xpath)))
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

        // Написать 20 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Interaction'
        // 3. Выбрать пункт 'Sortable'
        // 4. Перейти на вкладку List
        // 5. Отсортировать значения в убывающем порядке
        [Test]
        public void Test20_Sortable()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Interactions']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Sortable']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("sortable"));

            if (driver.FindElements(By.CssSelector(".list-group-item")).Count == 0
                || !driver.FindElement(By.CssSelector(".list-group-item")).Displayed)
            {
                Click(By.XPath("//*[normalize-space()='List']"));
            }
            WaitVisible(By.CssSelector(".list-group-item"));

            DragItemToPosition("Six", "One", 0);

            DragItemToPosition("Five", "One", 1);

            DragItemToPosition("Four", "One", 2);

            DragItemToPosition("Three", "One", 3);

            DragItemToPosition("Two", "One", 4);

            var texts = DisplayedItemTexts();

            Assert.That(texts,
                Is.EqualTo(new List<string> { "Six", "Five", "Four", "Three", "Two", "One" }));
        }

        private void DragItemBefore(string sourceText, string targetText)
        {
            var source = WaitVisible(
                By.XPath($"//div[contains(@class,'list-group-item')][normalize-space()='{sourceText}']"));
            var target = WaitVisible(
                By.XPath($"//div[contains(@class,'list-group-item')][normalize-space()='{targetText}']"));

            ScrollIntoView(source);
            int topEdgeOffset = -(target.Size.Height / 2) + 3;
            int sourceCenterOffset = (source.Location.Y + source.Size.Height / 2)
                - (target.Location.Y + target.Size.Height / 2);

            var actions = new Actions(driver).ClickAndHold(source);
            int steps = 10;
            for (int i = 1; i <= steps; i++)
            {
                int offsetY = sourceCenterOffset + (topEdgeOffset - sourceCenterOffset) * i / steps;
                actions.MoveToElement(target, 0, offsetY)
                    .Pause(TimeSpan.FromMilliseconds(60));
            }
            actions.Pause(TimeSpan.FromMilliseconds(500))
                .Release()
                .Perform();
        }

        private void DragItemToPosition(string sourceText, string targetText, int index)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                DragItemBefore(sourceText, targetText);
                try
                {
                    new WebDriverWait(driver, TimeSpan.FromSeconds(3))
                        .Until(d =>
                        {
                            var texts = DisplayedItemTexts();
                            return texts.Count > index && texts[index] == sourceText;
                        });
                    return;
                }
                catch (Exception)
                {
                }
            }

            Assert.Fail("Элемент " + sourceText + " не встал на позицию " + index);
        }

        private List<string> DisplayedItemTexts()
        {
            var texts = new List<string>();
            foreach (var item in driver.FindElements(By.CssSelector(".list-group-item")))
            {
                try
                {
                    if (item.Displayed)
                    {
                        texts.Add(item.Text.Trim());
                    }
                }
                catch (Exception)
                {
                }
            }
            return texts;
        }

        // Написать 21 тест
        // 1. Перейти на страницу https://demoqa.com/
        // 2. Перейти в раздел 'Interaction'
        // 3. Выбрать пункт 'Selectable'
        // 4. Перейти на вкладку Grid
        // 5. Выбрать все значения
        // 6. Снять все значения
        // 7. Выбрать только Five
        [Test]
        public void Test21_Selectable()
        {
            driver.Navigate().GoToUrl("https://demoqa.com/");
            var heading = WaitVisible(By.XPath("//h5[normalize-space()='Interactions']"));
            ScrollIntoView(heading);
            JsClick(heading.FindElement(By.XPath("..")));
            var menuSpan = WaitVisible(By.XPath("//span[normalize-space()='Selectable']"));
            ClickElement(menuSpan.FindElement(By.XPath("ancestor::a[1]")));
            wait.Until(d => d.Url.Contains("selectable"));

            Click(By.XPath("//*[normalize-space()='Grid']"));
            WaitVisible(By.XPath("//li[normalize-space()='One']"));

            string[] allItems =
                { "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };

            foreach (string item in allItems)
            {
                Click(By.XPath($"//li[normalize-space()='{item}']"));
            }

            foreach (string item in allItems)
            {
                Assert.That(ItemClass(item), Does.Contain("active"),
                    "Элемент " + item + " должен быть выбран");
            }

            foreach (string item in allItems)
            {
                Click(By.XPath($"//li[normalize-space()='{item}']"));
            }

            foreach (string item in allItems)
            {
                Assert.That(ItemClass(item), Does.Not.Contain("active"),
                    "Элемент " + item + " должен быть снят");
            }

            Click(By.XPath("//li[normalize-space()='Five']"));

            Assert.That(ItemClass("Five"), Does.Contain("active"));
            Assert.That(ItemClass("One"), Does.Not.Contain("active"));
            Assert.That(ItemClass("Nine"), Does.Not.Contain("active"));
        }

        private string ItemClass(string itemText)
        {
            return Find(By.XPath($"//li[normalize-space()='{itemText}']"))
                .GetAttribute("class") ?? "";
        }
    }
}
