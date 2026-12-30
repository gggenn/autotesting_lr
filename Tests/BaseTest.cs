using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace Tests
{
    public abstract class BaseTest
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--lang=en-US");
            options.AddArgument("--disable-notifications");
            driver = new ChromeDriver(options);

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            driver.Manage().Window.Maximize();
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
            driver = null;
        }

        protected IWebElement WaitVisible(By by)
        {
            return wait.Until(ExpectedConditions.ElementIsVisible(by));
        }

        protected IWebElement WaitClickable(By by)
        {
            return wait.Until(ExpectedConditions.ElementToBeClickable(by));
        }

        protected IWebElement Find(By by)
        {
            return driver.FindElement(by);
        }

        protected void ScrollIntoView(IWebElement element)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript(
                "arguments[0].scrollIntoView({block:'center'});", element);
        }

        protected void JsClick(IWebElement element)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
        }

        protected void Click(By by)
        {
            ClickElement(WaitClickable(by));
        }

        protected void Type(By by, string text)
        {
            var element = WaitVisible(by);
            ScrollIntoView(element);
            element.Clear();
            element.SendKeys(text);
        }

        protected void ClickElement(IWebElement element)
        {
            ScrollIntoView(element);
            try
            {
                element.Click();
            }
            catch (ElementClickInterceptedException)
            {
                JsClick(element);
            }
        }

        protected IWebElement WaitTextContains(By by, string text)
        {
            var element = WaitVisible(by);
            wait.Until(d => element.Text.Contains(text));
            return element;
        }

        protected void DoubleClick(By by)
        {
            var element = WaitVisible(by);
            ScrollIntoView(element);
            new Actions(driver).DoubleClick(element).Perform();

            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].dispatchEvent(new MouseEvent('dblclick', {bubbles: true, cancelable: true}));",
                    element);
            }
            catch (Exception)
            {
            }
        }

        protected void RightClick(By by)
        {
            var element = WaitVisible(by);
            ScrollIntoView(element);
            new Actions(driver).ContextClick(element).Perform();

            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].dispatchEvent(new MouseEvent('contextmenu', {bubbles: true, cancelable: true}));",
                    element);
            }
            catch (Exception)
            {
            }
        }

        protected IAlert WaitForAlert()
        {
            return wait.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });
        }
    }
}
