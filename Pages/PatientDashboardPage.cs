//using System;
//using OpenQA.Selenium;
//using OpenQA.Selenium.Appium;
//using OpenQA.Selenium.Appium.Windows;
//using OpenQA.Selenium.Support.UI;

//namespace SmartfitAutomationn.Pages
//{
//    public class PatientDashboardPage
//    {
//        private readonly WindowsDriver _driver;
//        private readonly WebDriverWait _wait;

//        public PatientDashboardPage(WindowsDriver driver)
//        {
//            _driver = driver;
//            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
//        }

//        public void ClickNewPatient()
//        {
//            var button = _wait.Until(d =>
//            {
//                try
//                {
//                    var element = d.FindElement(
//                        MobileBy.AccessibilityId("patientlist_link_import"));

//                    if (element.Displayed && element.Enabled)
//                        return element;
//                }
//                catch (NoSuchElementException) { }

//                try
//                {
//                    var element = d.FindElement(By.Name("New patient"));

//                    if (element.Displayed && element.Enabled)
//                        return element;
//                }
//                catch (NoSuchElementException) { }

//                try
//                {
//                    var element = d.FindElement(
//                        By.XPath("//Button[contains(@Name, 'Patient')]"));

//                    if (element.Displayed && element.Enabled)
//                        return element;
//                }
//                catch (NoSuchElementException) { }

//                return null;
//            });

//            button.Click();
//        }

//        public void EnterPatientName(string firstName, string lastName)
//        {
//            var firstNameField = _wait.Until(d =>
//                d.FindElement(
//                    MobileBy.AccessibilityId(
//                        "patientprofile_input-text_first-name")));

//            var lastNameField = _wait.Until(d =>
//                d.FindElement(
//                    MobileBy.AccessibilityId(
//                        "patientprofile_input-text_last-name")));

//            firstNameField.Clear();
//            firstNameField.SendKeys(firstName);

//            lastNameField.Clear();
//            lastNameField.SendKeys(lastName);
//        }

//        public void NavigateToAudiogram()
//        {
//            var audiogramLink = _wait.Until(d =>
//                d.FindElement(
//                    MobileBy.AccessibilityId(
//                        "patientdetailslayout_link_audiogram")));

//            audiogramLink.Click();
//        }
//    }
//}


using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;

namespace SmartfitAutomationn.Pages
{
    public class PatientDashboardPage
    {
        private readonly WindowsDriver _driver;
        private readonly WebDriverWait _wait;

        public PatientDashboardPage(WindowsDriver driver)
        {
            _driver = driver;

            _wait = new WebDriverWait(
                _driver,
                TimeSpan.FromSeconds(20));

            _wait.PollingInterval =
                TimeSpan.FromMilliseconds(300);
        }

        public void ClickNewPatient()
        {
            IWebElement button = _wait.Until(driver =>
            {
                var elements = driver.FindElements(
                    MobileBy.AccessibilityId(
                        "patientlist_link_import"));

                foreach (var element in elements)
                {
                    if (element.Displayed && element.Enabled)
                        return element;
                }

                return null;
            });

            button!.Click();

            Console.WriteLine("Clicked New Patient.");
        }

        public void EnterPatientName(
            string firstName,
            string lastName)
        {
            var firstNameField = _wait.Until(driver =>
            {
                var element = driver.FindElement(
                    MobileBy.AccessibilityId(
                        "patientprofile_input-text_first-name"));

                return element.Displayed && element.Enabled
                    ? element
                    : null;
            });

            var lastNameField = _wait.Until(driver =>
            {
                var element = driver.FindElement(
                    MobileBy.AccessibilityId(
                        "patientprofile_input-text_last-name"));

                return element.Displayed && element.Enabled
                    ? element
                    : null;
            });

            firstNameField!.Click();
            firstNameField.SendKeys(Keys.Control + "a");
            firstNameField.SendKeys(Keys.Backspace);
            firstNameField.SendKeys(firstName);

            lastNameField!.Click();
            lastNameField.SendKeys(Keys.Control + "a");
            lastNameField.SendKeys(Keys.Backspace);
            lastNameField.SendKeys(lastName);

            Console.WriteLine(
                $"Entered patient name: {firstName} {lastName}");
        }

        public void NavigateToAudiogram()
        {
            var audiogramLink = _wait.Until(driver =>
            {
                var element = driver.FindElement(
                    MobileBy.AccessibilityId(
                        "patientdetailslayout_link_audiogram"));

                return element.Displayed && element.Enabled
                    ? element
                    : null;
            });

            audiogramLink!.Click();

            Console.WriteLine("Opened Audiogram.");
        }
    }
}