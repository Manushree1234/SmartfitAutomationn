//using System;
//using SmartfitAutomationn.Drivers;
//using Reqnroll;

//namespace SmartfitAutomationn.Hooks
//{
//    [Binding]
//    public class AppiumHooks
//    {
//        [AfterScenario]
//        public void TearDown()
//        {
//            var driver = DriverContext.Driver;

//            if (driver == null)
//                return;

//            try
//            {
//                driver.Quit();
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine(
//                    $"Driver cleanup warning: {ex.Message}");
//            }
//            finally
//            {
//                try
//                {
//                    driver.Dispose();
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine(
//                        $"Dispose warning: {ex.Message}");
//                }

//                DriverContext.Driver = null;
//            }
//        }
//    }
//}

using System;
using SmartfitAutomationn.Drivers;
using Reqnroll;

namespace SmartfitAutomationn.Hooks
{
    [Binding]
    public class AppiumHooks
    {
        [AfterScenario]
        public void TearDown()
        {
            var driver = DriverContext.Driver;

            if (driver == null)
                return;

            try
            {
                driver.Quit();
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Driver cleanup warning: " + ex.Message);
            }
            finally
            {
                try
                {
                    driver.Dispose();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        "Driver dispose warning: " + ex.Message);
                }

                DriverContext.Driver = null;
            }
        }
    }
}