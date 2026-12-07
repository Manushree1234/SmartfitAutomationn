//using System;
//using OpenQA.Selenium;
//using OpenQA.Selenium.Appium;
//using OpenQA.Selenium.Appium.Windows;
//using OpenQA.Selenium.Support.UI;

//namespace SmartfitAutomationn.Pages
//{
//    public class EarpieceConfigurationPage
//    {
//        private readonly WindowsDriver _driver;
//        private readonly WebDriverWait _wait;

//        public EarpieceConfigurationPage(WindowsDriver driver)
//        {
//            _driver = driver;
//            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
//        }

//        public void SelectEarpieceType(string side, string type)
//        {
//            int index = side.Equals(
//                "left", StringComparison.OrdinalIgnoreCase) ? 1 : 2;

//            var element = _wait.Until(d =>
//            {
//                var elements = d.FindElements(
//                    By.XPath($"//*[@Name='{type}' or @Text='{type}']"));

//                if (elements.Count >= index)
//                {
//                    var target = elements[index - 1];

//                    if (target.Displayed && target.Enabled)
//                        return target;
//                }

//                return null;
//            });

//            element.Click();
//            System.Threading.Thread.Sleep(1500);
//        }

//        public void SelectDropdownOption(
//            string side,
//            string labelText,
//            string optionValue)
//        {
//            string label = labelText.Replace(":", "").Trim();

//            string value = optionValue.Contains(":")
//                ? optionValue.Split(':')[1].Trim()
//                : optionValue.Trim();

//            bool isLeft = side.Equals(
//                "left", StringComparison.OrdinalIgnoreCase);

//            string parentId = "";
//            string itemId = "";

//            // Earpiece selection
//            if (label.Equals(
//                "Earpiece", StringComparison.OrdinalIgnoreCase))
//            {
//                parentId = isLeft
//                    ? "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.LeftVentItems"
//                    : "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.RightVentItems";

//                if (value.Equals(
//                    "Open Dome", StringComparison.OrdinalIgnoreCase))
//                {
//                    itemId = isLeft
//                        ? "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.VentItemsAutomationIds.Open Dome.LEFT_EAR"
//                        : "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.VentItemsAutomationIds.Open Dome.RIGHT_EAR";
//                }
//                else if (value.Contains("0.6 - 1.2"))
//                {
//                    itemId = isLeft
//                        ? "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.VentItemsAutomationIds.Pressure.LEFT_EAR"
//                        : "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.VentItemsAutomationIds.Pressure.RIGHT_EAR";
//                }
//            }

//            // Tube selection
//            else if (label.Equals(
//                "Tube", StringComparison.OrdinalIgnoreCase))
//            {
//                parentId = isLeft
//                    ? "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.LeftTubeItems"
//                    : "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.RightTubeItems";

//                if (value == "1")
//                {
//                    itemId = isLeft
//                        ? "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.TubeItemsAutomationIds.12.LEFT_EAR"
//                        : "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.TubeItemsAutomationIds.11.RIGHT_EAR";
//                }
//                else if (value == "2")
//                {
//                    itemId = isLeft
//                        ? "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.TubeItemsAutomationIds.14.LEFT_EAR"
//                        : "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.TubeItemsAutomationIds.13.RIGHT_EAR";
//                }
//            }

//            // Dome size selection
//            else if (label.Equals(
//                "Dome Size", StringComparison.OrdinalIgnoreCase)
//                && value.Equals("M", StringComparison.OrdinalIgnoreCase))
//            {
//                parentId = isLeft
//                    ? "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.LeftDomeSizeItems"
//                    : "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.RightDomeSizeItems";

//                itemId = isLeft
//                    ? "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.DomeSizeItemsAutomationIds.6.LEFT_EAR"
//                    : "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.DomeSizeItemsAutomationIds.6.RIGHT_EAR";
//            }

//            if (string.IsNullOrWhiteSpace(parentId) ||
//                string.IsNullOrWhiteSpace(itemId))
//            {
//                throw new ArgumentException(
//                    $"No Automation ID mapping found for {labelText} -> {optionValue}, side: {side}");
//            }

//            var dropdown = _wait.Until(d =>
//            {
//                var element = d.FindElement(
//                    MobileBy.AccessibilityId(parentId));

//                return element.Displayed && element.Enabled
//                    ? element
//                    : null;
//            });

//            dropdown.Click();
//            System.Threading.Thread.Sleep(1000);

//            var option = _wait.Until(d =>
//            {
//                var element = d.FindElement(
//                    MobileBy.AccessibilityId(itemId));

//                return element.Displayed && element.Enabled
//                    ? element
//                    : null;
//            });

//            option.Click();
//            System.Threading.Thread.Sleep(500);
//        }
//    }
//}




using System;
using System.Linq;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;
namespace SmartfitAutomationn.Pages
{
    public class EarpieceConfigurationPage : BasePage
    {
        private const string RightEarpieceId =
            "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.RightVentItems";
        private const string LeftEarpieceId =
            "ConnectionAutomationIds.PhysicalPropertiesAutomationIds.LeftVentItems";

        public EarpieceConfigurationPage(WindowsDriver driver)
            : base(driver)
        {
        }
        private void SelectEarpiece(
            string automationId,
            string optionText)
        {
            var wait = new WebDriverWait(
                Driver,
                TimeSpan.FromSeconds(20));
            wait.PollingInterval =
                TimeSpan.FromMilliseconds(400);
            var dropdown = wait.Until(driver =>
            {
                var elements = driver.FindElements(
                    MobileBy.AccessibilityId(automationId));
                return elements.FirstOrDefault(
                    e => e.Displayed && e.Enabled);
            });

            if (dropdown == null)
            {
                throw new NoSuchElementException(
                    $"Earpiece dropdown not found: {automationId}");
            }

            dropdown.Click();

            Thread.Sleep(500);

            // WPF ComboBox keyboard type-ahead
            string normalizedText = string.Join(
                " ",
                optionText.Split(
                    new[] { ' ' },
                    StringSplitOptions.RemoveEmptyEntries));

            dropdown.SendKeys(normalizedText);
            dropdown.SendKeys(Keys.Enter);

            Thread.Sleep(500);

            Console.WriteLine(
                $"Selected earpiece option: {normalizedText}");
        }
        public void SelectEarpieceForBothEars(string optionText)
        {
            Console.WriteLine(
                "Selecting earpiece for RIGHT instrument...");
            SelectEarpiece(RightEarpieceId, optionText);
            Console.WriteLine(
                "Selecting earpiece for LEFT instrument...");
            SelectEarpiece(LeftEarpieceId, optionText);
            Console.WriteLine(
                "Earpiece selection attempted for both instruments.");
        }
    }
}


