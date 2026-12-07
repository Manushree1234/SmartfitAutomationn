
//using System;
//using System.Linq;
//using System.Runtime.InteropServices;
//using System.Threading;

//using OpenQA.Selenium;
//using OpenQA.Selenium.Appium;
//using OpenQA.Selenium.Appium.Windows;
//using OpenQA.Selenium.Support.UI;

//namespace SmartfitAutomationn.Pages
//{
//    public class SessionPage : BasePage
//    {
//        // =========================================
//        // AUTOMATION IDs
//        // =========================================

//        private const string NewSessionId =
//            "savepatientconfirmationdialog_button_fit";

//        private const string SimulateSessionId =
//            "fittingpath_link_simulate";

//        private const string ReSoundSensiaGroupId =
//            "accordionitem_accordion-item_familygroups-accordion-item-re-sound-sensia";

//        private const string SimulateButtonId =
//            "instruments_button_simulate";

//        // ReSound Sensia Inspect.exe coordinates
//        private const int SensiaGroupX = 337;
//        private const int SensiaGroupY = 196;

//        // =========================================
//        // WINDOWS MOUSE API
//        // =========================================

//        [DllImport("user32.dll", SetLastError = true)]
//        private static extern bool SetCursorPos(int x, int y);

//        [DllImport("user32.dll")]
//        private static extern void mouse_event(
//            uint dwFlags,
//            uint dx,
//            uint dy,
//            uint dwData,
//            UIntPtr dwExtraInfo);

//        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
//        private const uint MOUSEEVENTF_LEFTUP = 0x0004;

//        // =========================================
//        // CONSTRUCTOR
//        // =========================================

//        public SessionPage(WindowsDriver driver)
//            : base(driver)
//        {
//        }

//        // =========================================
//        // WAIT FOR ELEMENT
//        // =========================================

//        private IWebElement WaitForElement(
//            By locator,
//            int seconds = 20)
//        {
//            var wait = new WebDriverWait(
//                Driver,
//                TimeSpan.FromSeconds(seconds));

//            wait.PollingInterval =
//                TimeSpan.FromMilliseconds(500);

//            return wait.Until(d =>
//            {
//                var elements = d.FindElements(locator);

//                return elements.FirstOrDefault(
//                    e => e.Displayed && e.Enabled);
//            })!;
//        }

//        // =========================================
//        // NEW SESSION / FIT
//        // =========================================

//        public void StartNewSession()
//        {
//            Console.WriteLine(
//                "====================================");

//            Console.WriteLine(
//                "Starting New Session...");

//            Console.WriteLine(
//                "Searching for Fit button...");

//            // Attempt 1: Exact AutomationId

//            try
//            {
//                var fitButton = WaitForElement(
//                    MobileBy.AccessibilityId(NewSessionId),
//                    20);

//                Console.WriteLine(
//                    "Fit button found using AutomationId.");

//                fitButton.Click();

//                Console.WriteLine(
//                    "Fit button click action sent.");

//                Thread.Sleep(1500);

//                return;
//            }
//            catch (WebDriverException ex)
//            {
//                Console.WriteLine(
//                    "AutomationId attempt failed: " +
//                    ex.Message);
//            }

//            // Attempt 2: Accessible Name = Fit

//            try
//            {
//                var fitButton = WaitForElement(
//                    By.XPath("//*[@Name='Fit']"),
//                    10);

//                Console.WriteLine(
//                    "Fit button found using Name.");

//                fitButton.Click();

//                Console.WriteLine(
//                    "Fit button click action sent using Name.");

//                Thread.Sleep(1500);

//                return;
//            }
//            catch (WebDriverException ex)
//            {
//                Console.WriteLine(
//                    "Fit Name attempt failed: " +
//                    ex.Message);
//            }

//            // Attempt 3: Accessible Name = New Session

//            try
//            {
//                var newSessionButton = WaitForElement(
//                    By.XPath("//*[@Name='New Session']"),
//                    10);

//                Console.WriteLine(
//                    "New Session button found.");

//                newSessionButton.Click();

//                Console.WriteLine(
//                    "New Session click action sent.");

//                Thread.Sleep(1500);

//                return;
//            }
//            catch (WebDriverException ex)
//            {
//                Console.WriteLine(
//                    "New Session Name attempt failed: " +
//                    ex.Message);
//            }

//            SavePageSource(
//                "SmartFit_NewSession_Error.xml");

//            throw new NoSuchElementException(
//                "Could not find or click the Fit/New Session button. " +
//                "Page source saved to SmartFit_NewSession_Error.xml.");
//        }

//        // =========================================
//        // SIMULATE SESSION
//        // =========================================

//        public void ClickSimulateSession()
//        {
//            Console.WriteLine(
//                "Searching for Simulate Session...");

//            try
//            {
//                var element = WaitForElement(
//                    MobileBy.AccessibilityId(
//                        SimulateSessionId),
//                    20);

//                element.Click();

//                Console.WriteLine(
//                    "Simulate Session click action sent.");

//                Thread.Sleep(1500);

//                return;
//            }
//            catch (WebDriverException ex)
//            {
//                Console.WriteLine(
//                    "AutomationId attempt failed: " +
//                    ex.Message);
//            }

//            try
//            {
//                var element = WaitForElement(
//                    By.XPath("//*[@Name='Simulate Session']"),
//                    10);

//                element.Click();

//                Console.WriteLine(
//                    "Simulate Session click action sent using Name.");

//                Thread.Sleep(1500);

//                return;
//            }
//            catch (WebDriverException ex)
//            {
//                Console.WriteLine(
//                    "Name attempt failed: " +
//                    ex.Message);
//            }

//            SavePageSource(
//                "SmartFit_SimulateSession_Error.xml");

//            throw new NoSuchElementException(
//                "Could not locate Simulate Session.");
//        }

//        // =========================================
//        // RESOUND SENSIA
//        // =========================================

//        public void ClickReSoundSensia()
//        {
//            Console.WriteLine(
//                "Searching for ReSound Sensia...");

//            // Attempt 1: Parent Group AutomationId

//            try
//            {
//                var group = WaitForElement(
//                    MobileBy.AccessibilityId(
//                        ReSoundSensiaGroupId),
//                    15);

//                Console.WriteLine(
//                    "ReSound Sensia parent Group found.");

//                group.Click();

//                Thread.Sleep(1000);

//                Console.WriteLine(
//                    "Click action sent to ReSound Sensia Group.");

//                return;
//            }
//            catch (WebDriverException ex)
//            {
//                Console.WriteLine(
//                    "Parent Group attempt failed: " +
//                    ex.Message);
//            }

//            // Attempt 2: Text child Name

//            try
//            {
//                var textElement = WaitForElement(
//                    By.XPath("//*[@Name='ReSound Sensia']"),
//                    10);

//                textElement.Click();

//                Thread.Sleep(1000);

//                Console.WriteLine(
//                    "Click action sent to ReSound Sensia text.");

//                return;
//            }
//            catch (WebDriverException ex)
//            {
//                Console.WriteLine(
//                    "Text child attempt failed: " +
//                    ex.Message);
//            }

//            // Attempt 3: Inspect clickable point

//            Console.WriteLine(
//                "Trying Inspect clickable point X=337, Y=196.");

//            try
//            {
//                ClickAtScreenPosition(
//                    SensiaGroupX,
//                    SensiaGroupY);

//                Thread.Sleep(1500);

//                Console.WriteLine(
//                    "Mouse click action sent at inspected point.");

//                return;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine(
//                    "Coordinate click failed: " +
//                    ex.Message);
//            }

//            SavePageSource(
//                "SmartFit_ReSoundSensia_Error.xml");

//            throw new NoSuchElementException(
//                "Could not click ReSound Sensia.");
//        }

//        // =========================================
//        // NATIVE WINDOWS MOUSE CLICK
//        // =========================================

//        private void ClickAtScreenPosition(
//            int x,
//            int y)
//        {
//            bool moved = SetCursorPos(x, y);

//            if (!moved)
//            {
//                throw new InvalidOperationException(
//                    "Could not move mouse to " +
//                    x + ", " + y);
//            }

//            Thread.Sleep(300);

//            mouse_event(
//                MOUSEEVENTF_LEFTDOWN,
//                0,
//                0,
//                0,
//                UIntPtr.Zero);

//            Thread.Sleep(100);

//            mouse_event(
//                MOUSEEVENTF_LEFTUP,
//                0,
//                0,
//                0,
//                UIntPtr.Zero);
//        }

//        // =========================================
//        // HEARING DEVICE SELECTION
//        // =========================================

//        public void SelectHearingDevice(
//            string deviceName)
//        {
//            Console.WriteLine(
//                "Selecting hearing device: " +
//                deviceName);

//            try
//            {
//                ClickByName(deviceName);
//            }
//            catch (WebDriverException)
//            {
//                string partialName = deviceName;

//                if (deviceName.Contains("("))
//                {
//                    partialName = deviceName
//                        .Substring(
//                            0,
//                            deviceName.IndexOf('('))
//                        .Trim();
//                }

//                string xpath =
//                    "//*[contains(@Name," +
//                    ToXPathLiteral(partialName) +
//                    ")]";

//                var element = FindByXPath(xpath);

//                element.Click();
//            }

//            Console.WriteLine(
//                "Hearing device click action sent.");
//        }

//        // =========================================
//        // BOTH EARS
//        // =========================================

//        public void ClickBoth()
//        {
//            ClickByName("Both");
//        }

//        // =========================================
//        // SIMULATE
//        // =========================================

//        public void ClickSimulate()
//        {
//            ClickByAutomationId(
//                SimulateButtonId);
//        }

//        // =========================================
//        // CLICK ALL GRID - LEFT / RIGHT EAR
//        // =========================================

//        public void ClickSideAllGrid(
//            string earSide)
//        {
//            Console.WriteLine(
//                "Clicking All for " +
//                earSide + " ear...");

//            try
//            {
//                string xpath =
//                    "//*[(@Name='All' or @Text='All')]";

//                var elements = Driver.FindElements(
//                    By.XPath(xpath))
//                    .Where(e => e.Displayed && e.Enabled)
//                    .ToList();

//                if (elements.Count == 0)
//                {
//                    throw new NoSuchElementException(
//                        "No visible All elements found.");
//                }

//                IWebElement element;

//                if (earSide.Equals(
//                    "left",
//                    StringComparison.OrdinalIgnoreCase))
//                {
//                    element = elements.First();
//                }
//                else if (earSide.Equals(
//                    "right",
//                    StringComparison.OrdinalIgnoreCase))
//                {
//                    element = elements.Last();
//                }
//                else
//                {
//                    throw new ArgumentException(
//                        "Ear side must be left or right.");
//                }

//                element.Click();

//                Console.WriteLine(
//                    "Clicked All for " +
//                    earSide + " ear.");
//            }
//            catch (Exception ex)
//            {
//                SavePageSource(
//                    "SmartFit_ClickAllGrid_Error.xml");

//                throw new InvalidOperationException(
//                    "Could not click All for " +
//                    earSide + " ear. " +
//                    ex.Message);
//            }
//        }

//        // =========================================
//        // CONTINUE
//        // =========================================

//        public void ClickContinue()
//        {
//            ClickByName("Continue");
//        }

//        // =========================================
//        // SAVE
//        // =========================================

//        public void ClickSave()
//        {
//            ClickByName("Save");
//        }

//        // =========================================
//        // EXIT SMART FIT
//        // =========================================

//        public void ExitSmartFit()
//        {
//            ClickByName("Exit ReSound SmartFit");
//        }

//        // =========================================
//        // OPTION ROUTER
//        // =========================================

//        public void ClickOption(string option)
//        {
//            Console.WriteLine(
//                "Executing option: " + option);

//            switch (option.Trim().ToLowerInvariant())
//            {
//                case "new session":
//                case "fit":
//                    StartNewSession();
//                    break;

//                case "simulate session":
//                    ClickSimulateSession();
//                    break;

//                case "resound sensia":
//                    ClickReSoundSensia();
//                    break;

//                case "both":
//                    ClickBoth();
//                    break;

//                case "simulate":
//                    ClickSimulate();
//                    break;

//                case "continue":
//                    ClickContinue();
//                    break;

//                case "save":
//                    ClickSave();
//                    break;

//                case "exit resound smartfit":
//                    ExitSmartFit();
//                    break;

//                default:
//                    ClickByName(option);
//                    break;
//            }
//        }
//    }
//}



using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace SmartfitAutomationn.Pages
{
    public class SessionPage : BasePage
    {
        private const string NewSessionId =
            "savepatientconfirmationdialog_button_fit";

        private const string SimulateSessionId =
            "fittingpath_link_simulate";

        private const string ReSoundSensiaGroupId =
            "accordionitem_accordion-item_familygroups-accordion-item-re-sound-sensia";

        private const string SimulateButtonId =
            "instruments_button_simulate";

        private const string GainAdjustmentsId =
            "sidebar_button_header-gain-adjustment";

        private const string FineTuningId =
            "sidebar_button_fine-tuning-side-navigation";

        private const string AdjustmentOneId =
            "FittingAutomationIds.GainAutomationIds.AdjustmentItemsAutomationIds.1";

        private const string AdjustmentTwoId =
            "FittingAutomationIds.GainAutomationIds.AdjustmentItemsAutomationIds.2";

        private const string AllId = "app";

        private const string IncreaseId =
            "FittingAutomationIds.GainAutomationIds.AdjustmentItemsAutomationIds.Increase";

        private const string AddProgramId =
            "ProgramStripAutomationIds.AddProgramAction";

        private const int SensiaGroupX = 337;
        private const int SensiaGroupY = 196;

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll")]
        private static extern void mouse_event(
            uint dwFlags,
            uint dx,
            uint dy,
            uint dwData,
            UIntPtr dwExtraInfo);

        private const uint MouseLeftDown = 0x0002;
        private const uint MouseLeftUp = 0x0004;

        public SessionPage(WindowsDriver driver)
            : base(driver)
        {
        }

        // -----------------------------------------------------
        // NEW SESSION
        // -----------------------------------------------------

        public void StartNewSession()
        {
            try
            {
                ClickByAutomationId(NewSessionId);
            }
            catch (WebDriverException)
            {
                try
                {
                    ClickByName("Fit");
                }
                catch (WebDriverException)
                {
                    ClickByName("New Session");
                }
            }

            Console.WriteLine("Started New Session.");
        }

        // -----------------------------------------------------
        // SIMULATE SESSION
        // -----------------------------------------------------

        public void ClickSimulateSession()
        {
            Console.WriteLine("Waiting for Simulate Session...");

            var wait = new WebDriverWait(
                Driver,
                TimeSpan.FromSeconds(45));

            wait.PollingInterval = TimeSpan.FromMilliseconds(500);

            IWebElement simulateButton = wait.Until(driver =>
            {
                var elements = driver.FindElements(
                    MobileBy.AccessibilityId("fittingpath_link_simulate"));

                foreach (var element in elements)
                {
                    if (element.Displayed && element.Enabled)
                        return element;
                }

                return null;
            });

            simulateButton!.Click();

            Console.WriteLine("Clicked Simulate Session using AccessibilityId.");
        }

        // -----------------------------------------------------
        // RESOUND SENSIA
        // -----------------------------------------------------

        public void ClickReSoundSensia()
        {
            try
            {
                ClickByAutomationId(ReSoundSensiaGroupId);
            }
            catch (WebDriverException)
            {
                try
                {
                    ClickByName("ReSound Sensia");
                }
                catch (WebDriverException)
                {
                    ClickAtScreenPosition(
                        SensiaGroupX,
                        SensiaGroupY);
                }
            }

            Console.WriteLine("Selected ReSound Sensia.");
        }

        private void ClickAtScreenPosition(int x, int y)
        {
            SetCursorPos(x, y);

            Thread.Sleep(200);

            mouse_event(
                MouseLeftDown,
                0,
                0,
                0,
                UIntPtr.Zero);

            Thread.Sleep(100);

            mouse_event(
                MouseLeftUp,
                0,
                0,
                0,
                UIntPtr.Zero);

            Thread.Sleep(500);
        }

        // -----------------------------------------------------
        // HEARING DEVICE
        // -----------------------------------------------------

        public void SelectHearingDevice(string deviceName)
        {
            Console.WriteLine(
                "Selecting hearing device: " + deviceName);

            try
            {
                ClickByName(deviceName);
            }
            catch (WebDriverException)
            {
                string partialName = deviceName;

                if (deviceName.Contains("("))
                {
                    partialName = deviceName
                        .Substring(0, deviceName.IndexOf('('))
                        .Trim();
                }

                string xpath =
                    "//*[contains(@Name," +
                    ToXPathLiteral(partialName) + ")]";

                var element = FindByXPath(xpath);

                element.Click();
            }

            Console.WriteLine(
                "Hearing device click action sent.");
        }

        // -----------------------------------------------------
        // BOTH EARS
        // -----------------------------------------------------

        public void ClickBoth()
        {
            ClickByName("Both");

            Console.WriteLine("Selected Both.");
        }

        // -----------------------------------------------------
        // SIMULATE BUTTON
        // -----------------------------------------------------

        public void ClickSimulate()
        {
            ClickByAutomationId(SimulateButtonId);

            Console.WriteLine("Clicked Simulate.");
        }

        // -----------------------------------------------------
        // CONTINUE
        // -----------------------------------------------------

        public void ClickContinue()
        {
            ClickByName("Continue");

            Console.WriteLine("Clicked Continue.");
        }

        // -----------------------------------------------------
        // GAIN ADJUSTMENTS
        // -----------------------------------------------------

        public void ClickGainAdjustments()
        {
            ClickByAutomationId(GainAdjustmentsId);

            Console.WriteLine("Opened Gain Adjustments.");
        }

        // -----------------------------------------------------
        // FINE TUNING
        // -----------------------------------------------------

        public void ClickFineTuning()
        {
            ClickByAutomationId(FineTuningId);

            Console.WriteLine("Opened Fine Tuning.");
        }

        // -----------------------------------------------------
        // ADJUSTMENT 1 / 2
        // -----------------------------------------------------

        public void ClickAdjustment(string adjustment)
        {
            string id;

            switch (adjustment.Trim())
            {
                case "1":
                    id = AdjustmentOneId;
                    break;

                case "2":
                    id = AdjustmentTwoId;
                    break;

                default:
                    throw new ArgumentException(
                        "Unsupported adjustment: " + adjustment);
            }

            ClickByAutomationId(id);

            Console.WriteLine(
                "Selected adjustment " + adjustment);
        }

        // -----------------------------------------------------
        // ALL
        // -----------------------------------------------------

        public void ClickAll()
        {
            ClickByAutomationId(AllId);

            Console.WriteLine(
                "Clicked All using AutomationId: " + AllId);
        }

        // -----------------------------------------------------
        // UP ARROW
        // -----------------------------------------------------

        public void ClickUpArrow()
        {
            ClickByAutomationId(IncreaseId);

            Console.WriteLine("Clicked Up Arrow.");
        }

        // -----------------------------------------------------
        // ADD PROGRAM
        // -----------------------------------------------------

        public void ClickAddProgram()
        {
            ClickByAutomationId(AddProgramId);

            Console.WriteLine("Clicked Add Program.");
        }

        // -----------------------------------------------------
        // MUSIC
        // -----------------------------------------------------

        public void ClickMusic()
        {
            // The supplied Inspect details identify Music as a
            // ToolTip, not as a confirmed clickable control.
            // Try its accessible Name, but fail clearly if it
            // is not exposed as a clickable element.
            try
            {
                ClickByName("Music");
            }
            catch (WebDriverException ex)
            {
                throw new WebDriverException(
                    "Could not click Music. Inspect currently identifies " +
                    "Music as a ToolTip, not a confirmed clickable control. " +
                    "The clickable parent/menu item must be inspected. " +
                    ex.Message);
            }

            Console.WriteLine("Clicked Music.");
        }

        // -----------------------------------------------------
        // OUTDOOR
        // -----------------------------------------------------

        public void ClickOutdoor()
        {
            try
            {
                ClickByName("Outdoor");
            }
            catch (WebDriverException)
            {
                string xpath =
                    "//*[contains(@Name,'Outdoor')]";

                FindByXPath(xpath).Click();
            }

            Console.WriteLine("Selected Outdoor.");
        }

        // -----------------------------------------------------
        // SAVE
        // -----------------------------------------------------

        public void ClickSave()
        {
            ClickByName("Save");

            Console.WriteLine("Clicked Save.");
        }

        // -----------------------------------------------------
        // EXIT
        // -----------------------------------------------------

        public void ExitSmartFit()
        {
            ClickByName("Exit ReSound SmartFit");
        }

        // -----------------------------------------------------
        // GENERAL CLICK ROUTER
        // -----------------------------------------------------

        public void ClickOption(string option)
        {
            switch (option.Trim().ToLowerInvariant())
            {
                case "new session":
                case "fit":
                    StartNewSession();
                    break;

                case "simulate session":
                    ClickSimulateSession();
                    break;

                case "resound sensia":
                    ClickReSoundSensia();
                    break;

                case "both":
                    ClickBoth();
                    break;

                case "simulate":
                    ClickSimulate();
                    break;

                case "continue":
                    ClickContinue();
                    break;

                case "gain adjustments":
                    ClickGainAdjustments();
                    break;

                case "fine tuning":
                    ClickFineTuning();
                    break;

                case "1":
                case "2":
                    ClickAdjustment(option);
                    break;

                case "all":
                    ClickAll();
                    break;

                case "up arrow":
                    ClickUpArrow();
                    break;

                case "add program":
                    ClickAddProgram();
                    break;

                case "music":
                    ClickMusic();
                    break;

                case "outdoor":
                    ClickOutdoor();
                    break;

                case "save":
                    ClickSave();
                    break;

                case "exit":
                case "exit resound smartfit":
                    ExitSmartFit();
                    break;

                default:
                    ClickByName(option);
                    break;
            }
        }
    }
}




