using System.Text.RegularExpressions;
using OpenQA.Selenium;

namespace CoffeeShop.Tests.Utils
{
    public static class ScreenshotHelper
    {
        public static string CaptureScreenshot(IWebDriver driver, string testName)
        {
            try
            {
                var dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null && !File.Exists(Path.Combine(dir.FullName, "CoffeeShop.sln")) && dir.Parent != null)
                {
                    dir = dir.Parent;
                }

                var rootDir = dir != null && File.Exists(Path.Combine(dir.FullName, "CoffeeShop.sln"))
                    ? dir.FullName
                    : AppContext.BaseDirectory;

                var screenshotsDir = Path.Combine(rootDir, "TestResults", "Screenshots");
                if (!Directory.Exists(screenshotsDir))
                {
                    Directory.CreateDirectory(screenshotsDir);
                }

                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmssfff");
                var cleanTestName = Regex.Replace(testName, @"[^a-zA-Z0-9_\-]", "_");
                if (cleanTestName.Length > 80) cleanTestName = cleanTestName[..80];
                var fileName = $"{cleanTestName}_{timestamp}.png";
                var filePath = Path.Combine(screenshotsDir, fileName);

                if (driver is ITakesScreenshot takesScreenshot)
                {
                    var screenshot = takesScreenshot.GetScreenshot();
                    screenshot.SaveAsFile(filePath);
                    return filePath;
                }
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine($"Khong the chup anh man hinh: {ex.Message}");
            }

            return string.Empty;
        }
    }
}
