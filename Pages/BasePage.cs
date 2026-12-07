
//using System;
//using System.IO;
//using System.Linq;
//using System.Collections.Generic;
//using OpenQA.Selenium;
//using OpenQA.Selenium.Appium;
//using OpenQA.Selenium.Appium.Windows;
//using OpenQA.Selenium.Support.UI;
//namespace SmartfitAutomationn.Pages
//{
//    public class BasePage
//    {
//        protected readonly WindowsDriver Driver;
//        protected readonly WebDriverWait Wait;

//        public BasePage(WindowsDriver driver)
//        {
//            Driver = driver;

//            Wait = new WebDriverWait(
//                Driver,
//                TimeSpan.FromSeconds(20));

//            Wait.PollingInterval =
//                TimeSpan.FromMilliseconds(300);

//            Wait.IgnoreExceptionTypes(
//                typeof(NoSuchElementException),
//                typeof(StaleElementReferenceException));
//        }

//        // Find element using AutomationId

//        protected IWebElement FindByAutomationId(string id)
//        {
//            return Wait.Until(driver =>
//            {
//                var elements = driver.FindElements(
//                    MobileBy.AccessibilityId(id));

//                return elements.FirstOrDefault(
//                    e => e.Displayed && e.Enabled);
//            })!;
//        }

//        // Convert text into a safe XPath literal

//        protected string ToXPathLiteral(string value)
//        {
//            if (!value.Contains("'"))
//                return "'" + value + "'";

//            if (!value.Contains("\""))
//                return "\"" + value + "\"";

//            string[] parts = value.Split('\'');

//            return "concat(" +
//                string.Join(
//                    ", \"'\", ",
//                    parts.Select(part => "'" + part + "'")) +
//                ")";
//        }

//        // Find element using accessible Name

//        protected IWebElement FindByName(string name)
//        {
//            string xpath =
//                "//*[@Name=" + ToXPathLiteral(name) + "]";

//            return FindByXPath(xpath);
//        }

//        // Find element using XPath

//        protected IWebElement FindByXPath(string xpath)
//        {
//            return Wait.Until(driver =>
//            {
//                var elements = driver.FindElements(
//                    By.XPath(xpath));

//                return elements.FirstOrDefault(
//                    e => e.Displayed && e.Enabled);
//            })!;
//        }

//        // Find all elements using accessible Name

//        protected List<IWebElement> FindAllByName(string name)
//        {
//            string xpath =
//                "//*[@Name=" + ToXPathLiteral(name) + "]";

//            return Wait.Until(driver =>
//            {
//                var elements = driver.FindElements(
//                    By.XPath(xpath))
//                    .Where(e => e.Displayed && e.Enabled)
//                    .ToList();

//                return elements.Count > 0
//                    ? elements
//                    : null;
//            })!;
//        }

//        // Click using AutomationId

//        protected void ClickByAutomationId(string id)
//        {
//            var element = FindByAutomationId(id);

//            element.Click();

//            Console.WriteLine(
//                "Clicked AutomationId: " + id);
//        }

//        // Click using accessible Name

//        protected void ClickByName(string name)
//        {
//            var element = FindByName(name);

//            element.Click();

//            Console.WriteLine(
//                "Clicked element by Name: " + name);
//        }

//        // Click using partial Name

//        protected void ClickByNameContains(string name)
//        {
//            string xpath =
//                "//*[contains(@Name," +
//                ToXPathLiteral(name) + ")]";

//            var element = FindByXPath(xpath);

//            element.Click();

//            Console.WriteLine(
//                "Clicked element containing Name: " + name);
//        }

//        // Enter text using AutomationId

//        protected void EnterTextByAutomationId(
//            string id,
//            string value)
//        {
//            var element = FindByAutomationId(id);

//            element.Click();
//            element.SendKeys(Keys.Control + "a");
//            element.SendKeys(Keys.Backspace);
//            element.SendKeys(value);
//            element.SendKeys(Keys.Tab);

//            Console.WriteLine(
//                "Entered " + value + " into " + id);
//        }

//        // Save page source for debugging

//        public void SavePageSource(string fileName)
//        {
//            try
//            {
//                string path = Path.Combine(
//                    Path.GetTempPath(),
//                    fileName);

//                File.WriteAllText(
//                    path,
//                    Driver.PageSource);

//                Console.WriteLine(
//                    "Page source saved to: " + path);
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine(
//                    "Could not save page source: " +
//                    ex.Message);
//            }
//        }
//    }
//}


using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;

namespace SmartfitAutomationn.Pages
{
    public class BasePage
    {
        protected readonly WindowsDriver Driver;
        protected readonly WebDriverWait Wait;

        public BasePage(WindowsDriver driver)
        {
            Driver = driver;

            Wait = new WebDriverWait(
                Driver,
                TimeSpan.FromSeconds(20));

            Wait.PollingInterval =
                TimeSpan.FromMilliseconds(300);

            Wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException));
        }

        // Find an element using its AutomationId.
        protected IWebElement FindByAutomationId(string id)
        {
            return Wait.Until(driver =>
            {
                var elements = driver.FindElements(
                    MobileBy.AccessibilityId(id));

                return elements.FirstOrDefault(
                    element => element.Displayed && element.Enabled);
            })!;
        }

        // Convert text into a safe XPath literal.
        protected string ToXPathLiteral(string value)
        {
            if (!value.Contains("'"))
                return "'" + value + "'";

            if (!value.Contains("\""))
                return "\"" + value + "\"";

            string[] parts = value.Split('\'');

            return "concat(" +
                   string.Join(", \"'\", ", parts.Select(
                       part => "'" + part + "'")) +
                   ")";
        }

        // Find an element by its accessible Name.
        protected IWebElement FindByName(string name)
        {
            string xpath =
                "//*[@Name=" + ToXPathLiteral(name) + "]";

            return FindByXPath(xpath);
        }

        // Find an element using XPath.
        protected IWebElement FindByXPath(string xpath)
        {
            return Wait.Until(driver =>
            {
                var elements = driver.FindElements(
                    By.XPath(xpath));

                return elements.FirstOrDefault(
                    element => element.Displayed && element.Enabled);
            })!;
        }

        // Find all matching visible elements by Name.
        protected List<IWebElement> FindAllByName(string name)
        {
            string xpath =
                "//*[@Name=" + ToXPathLiteral(name) + "]";

            return Wait.Until(driver =>
            {
                var elements = driver.FindElements(
                        By.XPath(xpath))
                    .Where(element =>
                        element.Displayed && element.Enabled)
                    .ToList();

                return elements.Count > 0 ? elements : null;
            })!;
        }

        // Click using AutomationId.
        protected void ClickByAutomationId(string id)
        {
            var element = FindByAutomationId(id);

            element.Click();

            Console.WriteLine(
                "Clicked AutomationId: " + id);
        }

        // Click using accessible Name.
        protected void ClickByName(string name)
        {
            var element = FindByName(name);

            element.Click();

            Console.WriteLine(
                "Clicked element by Name: " + name);
        }

        // Click using partial accessible Name.
        protected void ClickByNameContains(string name)
        {
            string xpath =
                "//*[contains(@Name," +
                ToXPathLiteral(name) + ")]";

            var element = FindByXPath(xpath);

            element.Click();

            Console.WriteLine(
                "Clicked element containing Name: " + name);
        }

        // Enter text using AutomationId.
        protected void EnterTextByAutomationId(
            string id,
            string value)
        {
            var element = FindByAutomationId(id);

            element.Click();

            element.SendKeys(Keys.Control + "a");
            element.SendKeys(Keys.Backspace);
            element.SendKeys(value);
            element.SendKeys(Keys.Tab);

            Console.WriteLine(
                "Entered " + value + " into " + id);
        }

        // Save the current application page source for debugging.
        public void SavePageSource(string fileName)
        {
            try
            {
                string path = Path.Combine(
                    Path.GetTempPath(),
                    fileName);

                File.WriteAllText(
                    path,
                    Driver.PageSource);

                Console.WriteLine(
                    "Page source saved to: " + path);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Could not save page source: " + ex.Message);
            }
        }
    }
}

