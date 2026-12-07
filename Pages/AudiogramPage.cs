//using System;
//using OpenQA.Selenium;
//using OpenQA.Selenium.Appium;
//using OpenQA.Selenium.Appium.Windows;
//using OpenQA.Selenium.Support.UI;

//namespace SmartfitAutomationn.Pages
//{
//    public class AudiogramPage
//    {
//        private readonly WindowsDriver _driver;
//        private readonly WebDriverWait _wait;

//        public AudiogramPage(WindowsDriver driver)
//        {
//            _driver = driver;
//            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
//        }

//        public void PopulateSideAudiogram(
//            int earSideCode,
//            string p250,
//            string p1k,
//            string p4k)
//        {
//            if (earSideCode < 0 || earSideCode > 1)
//                throw new ArgumentOutOfRangeException(nameof(earSideCode));

//            Console.WriteLine(
//                $"Entering audiogram values for ear index {earSideCode}");

//            EnterAudiogramPoint(
//                "audiogramgrid_input-text_ac-250",
//                earSideCode,
//                p250,
//                "250 Hz");

//            EnterAudiogramPoint(
//                "audiogramgrid_input-text_ac-1-k",
//                earSideCode,
//                p1k,
//                "1 kHz");

//            EnterAudiogramPoint(
//                "audiogramgrid_input-text_ac-4-k",
//                earSideCode,
//                p4k,
//                "4 kHz");
//        }

//        private void EnterAudiogramPoint(
//            string automationId,
//            int earSideCode,
//            string dbValue,
//            string frequency)
//        {
//            var elements = _wait.Until(driver =>
//            {
//                var found = driver.FindElements(
//                    MobileBy.AccessibilityId(automationId));

//                return found.Count > earSideCode ? found : null;
//            });

//            var field = elements[earSideCode];

//            _wait.Until(driver => field.Displayed && field.Enabled);

//            field.Click();
//            field.SendKeys(Keys.Control + "a");
//            field.SendKeys(Keys.Backspace);
//            field.SendKeys(dbValue);

//            // Tab commits the value and triggers the graph update.
//            field.SendKeys(Keys.Tab);

//            Console.WriteLine(
//                $"Entered {frequency}: {dbValue} dB for ear index {earSideCode}");

//            // Allow Smart Fit to process the update before the next point.
//            System.Threading.Thread.Sleep(300);
//        }

//        public void ClickSave()
//        {
//            var saveButton = _wait.Until(driver =>
//            {
//                var element = driver.FindElement(
//                    MobileBy.AccessibilityId(
//                        "patientdetailslayout_button_save"));

//                return element.Displayed && element.Enabled
//                    ? element
//                    : null;
//            });

//            saveButton.Click();
//        }
//    }
//}


using System;
using System.Threading;

using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;

namespace SmartfitAutomationn.Pages
{
    public class AudiogramPage
    {
        private readonly WindowsDriver _driver;
        private readonly WebDriverWait _wait;

        public AudiogramPage(WindowsDriver driver)
        {
            _driver = driver;

            _wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(15));
        }

        public void PopulateSideAudiogram(
            int earSideCode,
            string p250,
            string p1k,
            string p4k)
        {
            if (earSideCode < 0 || earSideCode > 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(earSideCode));
            }

            Console.WriteLine(
                $"Entering audiogram values for ear index {earSideCode}");

            EnterAudiogramPoint(
                "audiogramgrid_input-text_ac-250",
                earSideCode,
                p250,
                "250 Hz");

            EnterAudiogramPoint(
                "audiogramgrid_input-text_ac-1-k",
                earSideCode,
                p1k,
                "1 kHz");

            EnterAudiogramPoint(
                "audiogramgrid_input-text_ac-4-k",
                earSideCode,
                p4k,
                "4 kHz");
        }

        private void EnterAudiogramPoint(
            string automationId,
            int earSideCode,
            string dbValue,
            string frequency)
        {
            var elements = _wait.Until(driver =>
            {
                var found = driver.FindElements(
                    MobileBy.AccessibilityId(automationId));

                return found.Count > earSideCode
                    ? found
                    : null;
            });

            var field = elements[earSideCode];

            _wait.Until(driver =>
                field.Displayed && field.Enabled);

            field.Click();

            field.SendKeys(Keys.Control + "a");
            field.SendKeys(Keys.Backspace);
            field.SendKeys(dbValue);

            // Tab commits the value and updates the audiogram graph.
            field.SendKeys(Keys.Tab);

            Console.WriteLine(
                $"Entered {frequency}: {dbValue} dB for ear index {earSideCode}");

            Thread.Sleep(300);
        }

        public void ClickSave()
        {
            var saveButton = _wait.Until(driver =>
            {
                var element = driver.FindElement(
                    MobileBy.AccessibilityId(
                        "patientdetailslayout_button_save"));

                return element.Displayed && element.Enabled
                    ? element
                    : null;
            });

            saveButton!.Click();

            Console.WriteLine("Clicked Save.");
        }
    }
}