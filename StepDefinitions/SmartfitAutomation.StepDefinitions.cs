//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.IO;
//using System.Threading;
//using Reqnroll;
//using OpenQA.Selenium.Appium;
//using OpenQA.Selenium.Appium.Windows;
//using SmartfitAutomationn.Drivers;
//using SmartfitAutomationn.Pages;

//namespace SmartfitAutomationn.StepDefinitions
//{
//    [Binding]
//    public class LaunchApplicationSteps
//    {
//        private WindowsDriver Driver =>
//            DriverContext.Driver ??
//            throw new InvalidOperationException(
//                "Windows Appium driver is not initialized.");

//        private PatientDashboardPage Dashboard =>
//            new PatientDashboardPage(Driver);

//        private AudiogramPage Audiogram =>
//            new AudiogramPage(Driver);

//        private SessionPage Session =>
//            new SessionPage(Driver);

//        private EarpieceConfigurationPage EarpieceConfig =>
//            new EarpieceConfigurationPage(Driver);

//        private IEnumerable<string> ResolveEars(string ear)
//        {
//            return ear.Equals(
//                "both",
//                StringComparison.OrdinalIgnoreCase)
//                ? new[] { "left", "right" }
//                : new[] { ear };
//        }

//        [Given("I launch the ReSound Smart Fit application")]
//        public void GivenILaunchTheReSoundSmartFitApplication()
//        {
//            string applicationPath =
//                @"C:\Program Files (x86)\ReSound\SmartFit\SmartFitSA.exe";

//            if (!File.Exists(applicationPath))
//            {
//                throw new FileNotFoundException(
//                    "ReSound Smart Fit application was not found.",
//                    applicationPath);
//            }

//            // Close an existing SmartFitSA process before launching.
//            foreach (var process in
//                     Process.GetProcessesByName("SmartFitSA"))
//            {
//                try
//                {
//                    process.Kill();
//                    process.WaitForExit();
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine(
//                        $"Could not close existing process: {ex.Message}");
//                }
//            }

//            Process.Start(new ProcessStartInfo
//            {
//                FileName = applicationPath,
//                UseShellExecute = true
//            });

//            Thread.Sleep(7000);

//            var options = new AppiumOptions
//            {
//                PlatformName = "Windows",
//                AutomationName = "Windows",
//                DeviceName = "WindowsPC",
//                App = "Root"
//            };

//            var driver = new WindowsDriver(
//                new Uri("http://127.0.0.1:4723"),
//                options);

//            driver.Manage().Timeouts().ImplicitWait =
//                TimeSpan.FromSeconds(10);

//            DriverContext.Driver = driver;

//            Console.WriteLine(
//                "ReSound Smart Fit launched successfully.");
//        }

//        [When("i click new patient")]
//        public void WhenIClickNewPatient()
//        {
//            Dashboard.ClickNewPatient();
//        }

//        [When("i enter firstname {string} and lastname {string}")]
//        public void WhenIEnterPatientName(
//            string firstName,
//            string lastName)
//        {
//            Dashboard.EnterPatientName(firstName, lastName);
//        }

//        [When("i click audiogram")]
//        public void WhenIClickAudiogram()
//        {
//            Dashboard.NavigateToAudiogram();
//        }

//        [When("i enter audiogram points for left side: 250Hz {string}, 1kHz {string}, 4kHz {string}")]
//        public void WhenIEnterLeftAudiogram(
//            string h250,
//            string k1,
//            string h4)
//        {
//            Audiogram.PopulateSideAudiogram(
//                0,
//                h250,
//                k1,
//                h4);
//        }

//        [When("i enter audiogram points for right side: 250Hz {string}, 1kHz {string}, 4kHz {string}")]
//        public void WhenIEnterRightAudiogram(
//            string h250,
//            string k1,
//            string h4)
//        {
//            Audiogram.PopulateSideAudiogram(
//                1,
//                h250,
//                k1,
//                h4);
//        }

//        [When("i click save")]
//        public void WhenIClickSave()
//        {
//            Audiogram.ClickSave();
//        }

//        [When("I select the hearing device {string}")]
//        public void WhenISelectHearingDevice(string deviceName)
//        {
//            Session.SelectHearingDevice(deviceName);
//        }

//        // Handles steps such as:
//        // I click "New Session"
//        // I click "Simulate Session"
//        // I click "Both"
//        // I click "All"

//        [When(@"^[Ii] click ""(.*)""$")]
//        [Then(@"^[Ii] click ""(.*)""$")]
//        public void WhenIClickOption(string option)
//        {
//            ExecuteClickLoop(option, 1);
//        }

//        // Handles:
//        // I click "Up Arrow" three times

//        [When(@"^[Ii] click ""(.*)"" three times$")]
//        public void WhenIClickOptionThreeTimes(string option)
//        {
//            ExecuteClickLoop(option, 3);
//        }

//        private void ExecuteClickLoop(
//            string option,
//            int loopCount)
//        {
//            string cleanOption = option.Trim();

//            if (cleanOption.Equals(
//                "New Session",
//                StringComparison.OrdinalIgnoreCase))
//            {
//                cleanOption = "Fit";
//            }

//            for (int i = 0; i < loopCount; i++)
//            {
//                Session.ClickOption(cleanOption);

//                Console.WriteLine(
//                    $"[Loop {i + 1}/{loopCount}] " +
//                    $"Executed: {cleanOption}");

//                if (loopCount > 1 && i < loopCount - 1)
//                {
//                    Thread.Sleep(1000);
//                }
//            }
//        }

//        // Domes selection

//        [When("for {string} ear i click domes")]
//        public void WhenIClickDomes(string ear)
//        {
//            foreach (string side in ResolveEars(ear))
//            {
//                EarpieceConfig.SelectEarpieceType(
//                    side,
//                    "Domes");
//            }
//        }

//        // Earmolds selection

//        [When("for {string} ear i click earmolds")]
//        public void WhenIClickEarmolds(string ear)
//        {
//            foreach (string side in ResolveEars(ear))
//            {
//                EarpieceConfig.SelectEarpieceType(
//                    side,
//                    "Earmolds");
//            }
//        }

//        // Supports a side-specific All selection if used in the feature.

//        [When("for {string} ear i click {string}")]
//        public void WhenIClickAllSideGrid(
//            string ear,
//            string option)
//        {
//            if (option.Equals(
//                "All",
//                StringComparison.OrdinalIgnoreCase))
//            {
//                foreach (string side in ResolveEars(ear))
//                {
//                    Session.ClickSideAllGrid(side);
//                }
//            }
//        }

//        // Earpiece selection

//        [When("for {string} ear i want add ear piece select {string}")]
//        public void WhenISelectEarpiece(
//            string ear,
//            string style)
//        {
//            foreach (string side in ResolveEars(ear))
//            {
//                EarpieceConfig.SelectDropdownOption(
//                    side,
//                    "Earpiece:",
//                    style);
//            }
//        }

//        // Tube selection

//        [When("for {string} ear i click tube select {string}")]
//        public void WhenISelectTube(
//            string ear,
//            string tube)
//        {
//            foreach (string side in ResolveEars(ear))
//            {
//                EarpieceConfig.SelectDropdownOption(
//                    side,
//                    "Tube:",
//                    tube);
//            }
//        }

//        // Dome size selection

//        [When("for {string} ear i click domesize select {string}")]
//        public void WhenISelectDomeSize(
//            string ear,
//            string size)
//        {
//            foreach (string side in ResolveEars(ear))
//            {
//                EarpieceConfig.SelectDropdownOption(
//                    side,
//                    "Dome Size:",
//                    size);
//            }
//        }
//    }
//}



using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Reqnroll;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using SmartfitAutomationn.Drivers;
using SmartfitAutomationn.Pages;
namespace SmartfitAutomationn.StepDefinitions
{
    [Binding]
    public class LaunchApplicationSteps
    {
        // DRIVER
        private WindowsDriver Driver =>
            DriverContext.Driver
            ?? throw new InvalidOperationException(
                "Appium driver has not been initialized.");
        // PAGE OBJECTS
        private PatientDashboardPage Patient =>
            new PatientDashboardPage(Driver);
        private AudiogramPage Audiogram =>
            new AudiogramPage(Driver);

        private SessionPage Session =>
            new SessionPage(Driver);

        private EarpieceConfigurationPage EarpieceConfig =>
            new EarpieceConfigurationPage(Driver);

        // LAUNCH APPLICATION
        [Given("I launch the ReSound Smart Fit application")]
        public void GivenILaunchTheReSoundSmartFitApplication()
        {
            string applicationPath =
                @"C:\Program Files (x86)\ReSound\SmartFit\SmartFitSA.exe";

            if (!File.Exists(applicationPath))
            {
                throw new FileNotFoundException(
                    "Smart Fit application was not found.",
                    applicationPath);
            }

            // Close any existing SmartFitSA process.
            foreach (Process process in
                     Process.GetProcessesByName("SmartFitSA"))
            {
                try
                {
                    process.Kill();
                    process.WaitForExit(5000);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        "Could not close previous Smart Fit process: " +
                        ex.Message);
                }
            }

            // Start Smart Fit.
            Process.Start(new ProcessStartInfo
            {
                FileName = applicationPath,
                UseShellExecute = true
            });

            Console.WriteLine(
                "Smart Fit application launch requested.");

            Thread.Sleep(7000);

            // Connect Appium to Windows desktop Root session.
            var options = new AppiumOptions
            {
                PlatformName = "Windows",
                AutomationName = "Windows",
                DeviceName = "WindowsPC",
                App = "Root"
            };

            var driver = new WindowsDriver(
                new Uri("http://127.0.0.1:4723"),
                options,
                TimeSpan.FromSeconds(180));

            driver.Manage().Timeouts().ImplicitWait =
                TimeSpan.Zero;

            DriverContext.Driver = driver;

            Console.WriteLine(
                "Connected to Windows desktop using Appium.");
        }

        // NEW PATIENT
        [When(@"^[Ii] click new patient$")]
        public void WhenIClickNewPatient()
        {
            Patient.ClickNewPatient();
        }

        // ENTER PATIENT NAME
       
        [When(@"^[Ii] enter firstname ""(.*)"" and lastname ""(.*)""$")]
        public void WhenIEnterPatientName(
            string firstName,
            string lastName)
        {
            Patient.EnterPatientName(
                firstName,
                lastName);
        }

        // -----------------------------------------------------
        // OPEN AUDIOGRAM
        // -----------------------------------------------------

        [When(@"^[Ii] click audiogram$")]
        public void WhenIClickAudiogram()
        {
            Patient.NavigateToAudiogram();
        }

        // -----------------------------------------------------
        // LEFT AUDIOGRAM
        // -----------------------------------------------------

        [When(@"^[Ii] enter audiogram points for left side: 250Hz ""(.*)"", 1kHz ""(.*)"", 4kHz ""(.*)""$")]
        public void WhenIEnterLeftAudiogramPoints(
            string p250,
            string p1k,
            string p4k)
        {
            Audiogram.PopulateSideAudiogram(
                0,
                p250,
                p1k,
                p4k);
        }

        // -----------------------------------------------------
        // RIGHT AUDIOGRAM
        // -----------------------------------------------------

        [When(@"^[Ii] enter audiogram points for right side: 250Hz ""(.*)"", 1kHz ""(.*)"", 4kHz ""(.*)""$")]
        public void WhenIEnterRightAudiogramPoints(
            string p250,
            string p1k,
            string p4k)
        {
            Audiogram.PopulateSideAudiogram(
                1,
                p250,
                p1k,
                p4k);
        }

        // -----------------------------------------------------
        // SAVE PATIENT
        // -----------------------------------------------------

        [When(@"^[Ii] click save$")]
        public void WhenIClickSave()
        {
            Audiogram.ClickSave();
        }

        // -----------------------------------------------------
        // SELECT HEARING DEVICE
        // -----------------------------------------------------

        [When(@"^I select the hearing device ""(.*)""$")]
        public void WhenISelectTheHearingDevice(
            string deviceName)
        {
            Session.SelectHearingDevice(deviceName);
        }

        // -----------------------------------------------------
        // SELECT EARPIECE FOR BOTH EARS
        // -----------------------------------------------------

        [When(@"^for ""(.*)"" ear i select earpiece ""(.*)""$")]
        public void WhenISelectEarpieceForEar(
            string ear,
            string optionText)
        {
            if (!ear.Equals(
                "both",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "This step currently supports 'both' ears only. " +
                    "Received: " + ear);
            }

            EarpieceConfig.SelectEarpieceForBothEars(
                optionText);
        }

        // -----------------------------------------------------
        // GENERIC CLICK
        // -----------------------------------------------------

        [When(@"^[Ii] click ""(.*)""$")]
        [Then(@"^[Ii] click ""(.*)""$")]
        public void WhenIClickOption(string option)
        {
            Session.ClickOption(option);
        }

        // -----------------------------------------------------
        // CLICK THREE TIMES
        // -----------------------------------------------------

        [When(@"^[Ii] click ""(.*)"" three times$")]
        public void WhenIClickOptionThreeTimes(
            string option)
        {
            for (int i = 0; i < 3; i++)
            {
                Session.ClickOption(option);

                Thread.Sleep(200);
            }
        }
    }
}

