using System;
using System.Linq;
using System.Collections.ObjectModel;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Tests
{
    [TestFixture]
    public class Ind1 : BaseTest
    {
        private const string SiteUrl = "https://omgtu.ru/";

        private const string GroupName = "ИСТм-251";

        // Тест 1: поиск по сайту — ввести запрос, выбрать раздел в списке, искать.
        [Test]
        public void Ind1_Test1_SearchWithSelect()
        {
            driver.Navigate().GoToUrl(SiteUrl);
            wait.Until(d =>
                d.Title.IndexOf("ОмГТУ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                d.PageSource.IndexOf("технический университет", StringComparison.OrdinalIgnoreCase) >= 0);

            var input = FindSearchInput();
            Assert.That(input, Is.Not.Null, "Поле поиска после клика по лупе не появилось");
            ScrollIntoView(input);
            input.Clear();
            input.SendKeys("Расписание");
            ClickSearchSubmit();

            WaitPageContainsAny("Результаты поиска");
            var select = new SelectElement(WaitVisible(By.Name("where")));
            select.SelectByText("Новости");
            ClickSearchSubmit();

            try
            {
                wait.Until(d =>
                    d.Url.IndexOf("iblock_news", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    SelectedWhereIsNews());
            }
            catch (Exception)
            {
            }

            bool ok =
                driver.PageSource.IndexOf("Результаты поиска", StringComparison.OrdinalIgnoreCase) >= 0 &&
                (driver.Url.IndexOf("iblock_news", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 SelectedWhereIsNews());
            Assert.That(ok, Is.True,
                "Поиск с выбором раздела «Новости» не применился (адрес: " + driver.Url + ")");
        }

        // Тест 2: раздел «Абитуриентам» — открыть и кликнуть карточку «Памятка…».
        [Test]
        public void Ind1_Test2_AbiturientsSection()
        {
            driver.Navigate().GoToUrl(SiteUrl);
            wait.Until(d =>
                d.Title.IndexOf("ОмГТУ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                d.PageSource.IndexOf("технический университет", StringComparison.OrdinalIgnoreCase) >= 0);

            ClickLinkByText("Абитуриентам");
            WaitPageContainsAny("Абитуриентам");
            string before = driver.Url;
            var handlesBefore = driver.WindowHandles;

            ClickLinkByText("Памятка для поступающих");

            bool tabOpened = TrySwitchToNewTab(handlesBefore);
            if (!tabOpened)
            {
                try { wait.Until(d => d.Url != before); } catch (Exception) { }
            }

            bool opened = tabOpened || driver.Url != before;
            Assert.That(opened, Is.True,
                "После клика по карточке «Памятка для поступающих» страница не изменилась и новая вкладка не открылась");
        }

        // Тест 3: расписание группы 
        [Test]
        public void Ind1_Test3_ScheduleGroup()
        {
            driver.Navigate().GoToUrl(SiteUrl);
            wait.Until(d =>
                d.Title.IndexOf("ОмГТУ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                d.PageSource.IndexOf("технический университет", StringComparison.OrdinalIgnoreCase) >= 0);

            ClickLinkByText("Расписание");
            var toSchedule = WaitClickableByText("Перейти к расписанию");
            Assert.That(toSchedule, Is.Not.Null, "Кнопка «Перейти к расписанию» не нашлась");
            ClickElement(toSchedule);

            var groupTab = FindVisibleClickableExact("Группа", preferTop: true);
            if (groupTab != null)
            {
                try { ClickElement(groupTab); } catch (Exception) { /* вкладка уже активна */ }
            }

            var input = WaitVisible(By.XPath(
                "//input[@id='autocomplete-group' or contains(@placeholder,'Группа')]"));
            ScrollIntoView(input);
            input.Clear();
            input.SendKeys(GroupName);

            // Подсказку ждём по 5 с и жмём Enter, пока не появится.
            IWebElement suggestion = WaitScheduleSuggestion(5);
            for (int attempt = 0; attempt < 3 && suggestion == null; attempt++)
            {
                input.SendKeys(Keys.Enter);
                suggestion = WaitScheduleSuggestion(5);
            }

            Assert.That(suggestion, Is.Not.Null,
                "Подсказка с группой " + GroupName + " в расписании не появилась");
            ClickElement(suggestion);

            WaitPageContainsAnyLong("пара");
            Assert.That(driver.PageSource.IndexOf("пара", StringComparison.OrdinalIgnoreCase),
                Is.GreaterThanOrEqualTo(0),
                "После выбора группы сетка расписания не загрузилась");
        }

        // Тест 4: телефон — раскрыть «Ректор», проверить таблицу контактов
        [Test]
        public void Ind1_Test4_PhoneContactsExpand()
        {
            driver.Navigate().GoToUrl(SiteUrl);
            wait.Until(d =>
                d.Title.IndexOf("ОмГТУ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                d.PageSource.IndexOf("технический университет", StringComparison.OrdinalIgnoreCase) >= 0);

            var phone = FindPhoneButton();
            Assert.That(phone, Is.Not.Null, "Иконка телефона в шапке не нашлась");
            ClickElement(phone);

            var rector = WaitClickableExact("Ректор", preferTop: true);
            Assert.That(rector, Is.Not.Null, "Раздел «Ректор» в панели телефона не нашёлся");
            ClickElement(rector);

            WaitPageContainsAny("Расположение");

            bool headerShown = false;
            try
            {
                headerShown = wait.Until(d => FindDisplayedExact("Расположение") != null);
            }
            catch (Exception)
            {
            }

            bool ok = headerShown &&
                driver.PageSource.IndexOf("Сотрудник", StringComparison.OrdinalIgnoreCase) >= 0 &&
                driver.PageSource.IndexOf("Телефон", StringComparison.OrdinalIgnoreCase) >= 0 &&
                driver.PageSource.IndexOf("Расположение", StringComparison.OrdinalIgnoreCase) >= 0;
            Assert.That(ok, Is.True,
                "Таблица контактов (Сотрудник/Телефон/Расположение) не раскрылась");
        }

        // Тест 5: первая новость на главной -> страница статьи
        [Test]
        public void Ind1_Test5_HomeNewsArticle()
        {
            driver.Navigate().GoToUrl(SiteUrl);
            wait.Until(d =>
                d.Title.IndexOf("ОмГТУ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                d.PageSource.IndexOf("технический университет", StringComparison.OrdinalIgnoreCase) >= 0);

            var heading = FindNewsHeading();
            Assert.That(heading, Is.Not.Null, "Заголовок «Новости» на главной не нашёлся");
            string before = driver.Url;
            var handlesBefore = driver.WindowHandles;

            string title = ClickFirstLongLinkAfter(heading);
            Assert.That(title, Is.Not.Null, "Под заголовком «Новости» нет карточек новостей");
            string headlineStart = Normalize(title);
            if (headlineStart.Length > 30)
            {
                headlineStart = headlineStart.Substring(0, 30);
            }

            bool tabOpened = TrySwitchToNewTab(handlesBefore);
            if (!tabOpened)
            {
                try { wait.Until(d => d.Url != before); } catch (Exception) { }
            }

            bool opened = tabOpened || driver.Url != before;
            bool ok = opened &&
                (driver.PageSource.IndexOf(headlineStart, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 driver.PageSource.IndexOf("Новости", StringComparison.OrdinalIgnoreCase) >= 0);
            Assert.That(ok, Is.True,
                "Страница новости после клика по карточке не открылась");
        }

        private IWebElement FindVisibleLink(string text)
        {
            var by = By.XPath($"//a[contains(normalize-space(.),'{text}')]");
            foreach (var link in driver.FindElements(by))
            {
                if (link.Displayed)
                {
                    return link;
                }
            }
            return null;
        }

        private void ClickLinkByText(string text)
        {
            var link = FindVisibleLink(text);
            Assert.That(link, Is.Not.Null, $"Ссылка «{text}» на странице не нашлась");
            ClickElement(link);
        }

        private IWebElement FindVisibleClickableByText(string text)
        {
            var by = By.XPath(
                $"//a[contains(normalize-space(.),'{text}')] | //button[contains(normalize-space(.),'{text}')]");
            foreach (var element in driver.FindElements(by))
            {
                if (element.Displayed)
                {
                    return element;
                }
            }
            return null;
        }

        private IWebElement WaitClickableByText(string text)
        {
            try
            {
                return wait.Until(d => FindVisibleClickableByText(text));
            }
            catch (Exception)
            {
                return null;
            }
        }

        private IWebElement FindVisibleClickableExact(string text, bool preferTop)
        {
            var by = By.XPath(
                $"//a[normalize-space(.)='{text}'] | //button[normalize-space(.)='{text}']" +
                $" | //span[normalize-space(.)='{text}'] | //div[normalize-space(.)='{text}']" +
                $" | //li[normalize-space(.)='{text}']");
            IWebElement first = null;
            foreach (var element in driver.FindElements(by))
            {
                if (!element.Displayed)
                {
                    continue;
                }
                if (first == null)
                {
                    first = element;
                }
                if (preferTop && element.Location.Y < 500)
                {
                    return element;
                }
            }
            return first;
        }

        private IWebElement WaitClickableExact(string text, bool preferTop)
        {
            try
            {
                return wait.Until(d => FindVisibleClickableExact(text, preferTop));
            }
            catch (Exception)
            {
                return null;
            }
        }

        private bool TrySwitchToNewTab(ReadOnlyCollection<string> handlesBefore)
        {
            bool tabOpened = false;
            try
            {
                tabOpened = wait.Until(d => d.WindowHandles.Count > handlesBefore.Count);
            }
            catch (Exception)
            {
                return false;
            }

            if (!tabOpened)
            {
                return false;
            }
            foreach (string handle in driver.WindowHandles)
            {
                if (!handlesBefore.Contains(handle))
                {
                    driver.SwitchTo().Window(handle);
                    break;
                }
            }
            return true;
        }

        private IWebElement FindDisplayedExact(string text)
        {
            foreach (var element in driver.FindElements(By.XPath($"//*[normalize-space()='{text}']")))
            {
                if (element.Displayed)
                {
                    return element;
                }
            }
            return null;
        }

        private IWebElement FindVisibleByName(string name)
        {
            foreach (var element in driver.FindElements(By.Name(name)))
            {
                if (element.Displayed && element.Enabled)
                {
                    return element;
                }
            }
            return null;
        }

        private IWebElement FindSearchInput()
        {
            var input = FindVisibleByName("q");
            if (input != null)
            {
                return input;
            }

            var icon = FindSearchIcon();
            if (icon != null)
            {
                ClickElement(icon);
            }

            try
            {
                return wait.Until(d => FindVisibleByName("q"));
            }
            catch (Exception)
            {
                return FindVisibleByName("q");
            }
        }

        private IWebElement FindSearchIcon()
        {
            var candidates = new[]
            {
                "//a[contains(@href,'/search/?q=')]",
                "//i[contains(@class,'fa-magnifying-glass')]/ancestor::a[1]",
            };
            foreach (string xpath in candidates)
            {
                foreach (var element in driver.FindElements(By.XPath(xpath)))
                {
                    if (element.Displayed)
                    {
                        return element;
                    }
                }
            }
            return null;
        }

        private void ClickSearchSubmit()
        {
            foreach (var submit in driver.FindElements(By.XPath(
                "//input[@type='submit' and @value='Искать']")))
            {
                if (submit.Displayed)
                {
                    ClickElement(submit);
                    return;
                }
            }

            var button = FindVisibleClickableExact("Искать", preferTop: false);
            Assert.That(button, Is.Not.Null, "Кнопка «Искать» не нашлась");
            ClickElement(button);
        }

        private bool SelectedWhereIsNews()
        {
            try
            {
                var selectElement = FindVisibleByName("where");
                if (selectElement == null)
                {
                    return false;
                }
                var select = new SelectElement(selectElement);
                return select.SelectedOption.Text
                    .IndexOf("Новости", StringComparison.OrdinalIgnoreCase) >= 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private IWebElement FindPhoneButton()
        {
            var candidates = new[]
            {
                "//a[contains(@href,'phonebook')]",
            };
            foreach (string xpath in candidates)
            {
                foreach (var element in driver.FindElements(By.XPath(xpath)))
                {
                    if (element.Displayed)
                    {
                        return element;
                    }
                }
            }
            return null;
        }

        private IWebElement FindScheduleSuggestion()
        {
            var by = By.XPath(
                $"//li[contains(@class,'ui-autocomplete-list-item')]//div[normalize-space()='{GroupName}']");
            foreach (var element in driver.FindElements(by))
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
        }

        private IWebElement WaitScheduleSuggestion(int seconds)
        {
            try
            {
                var longWait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
                return longWait.Until(d => FindScheduleSuggestion());
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void WaitPageContainsAnyLong(string text)
        {
            var longWait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            longWait.Until(d =>
                d.PageSource.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
            Assert.That(driver.PageSource.IndexOf(text, StringComparison.OrdinalIgnoreCase),
                Is.GreaterThanOrEqualTo(0),
                "На странице расписания нет текста: " + text);
        }

        private IWebElement FindNewsHeading()
        {
            var by = By.XPath(
                "//h1[normalize-space()='Новости'] | //h2[normalize-space()='Новости'] | //h3[normalize-space()='Новости']");
            IWebElement first = null;
            foreach (var heading in driver.FindElements(by))
            {
                if (!heading.Displayed)
                {
                    continue;
                }
                if (first == null)
                {
                    first = heading;
                }
                if (FindLongLinkAfter(heading) != null)
                {
                    return heading;
                }
            }
            return first;
        }

        private IWebElement FindLongLinkAfter(IWebElement heading)
        {
            int top = heading.Location.Y;
            foreach (var link in driver.FindElements(By.XPath("//a[contains(@class,'news-card__link')]")))
            {
                if (link.Displayed && link.Location.Y > top)
                {
                    return link;
                }
            }
            return null;
        }

        private string ClickFirstLongLinkAfter(IWebElement heading)
        {
            var link = FindLongLinkAfter(heading);
            if (link == null)
            {
                return null;
            }
            string text = link.Text;
            ClickElement(link);
            return text;
        }

        private static string Normalize(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return "";
            }
            return string.Join(" ", text.Split(
                new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries));
        }

        private void WaitPageContainsAny(params string[] texts)
        {
            wait.Until(d => texts.Any(text =>
                d.PageSource.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0));
            bool ok = texts.Any(text =>
                driver.PageSource.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
            Assert.That(ok, Is.True,
                "На странице нет текста: " + string.Join(" / ", texts));
        }
    }
}
