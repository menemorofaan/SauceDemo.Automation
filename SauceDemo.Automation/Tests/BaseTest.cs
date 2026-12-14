using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Allure.NUnit;
using Allure.Net.Commons;

namespace SauceDemo.Automation.Tests;

[AllureNUnit]
public class BaseTest : PageTest
{
    // Override the ContextOptions method to configure video recording for the test context
    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            RecordVideoDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Videos"),
            RecordVideoSize = new RecordVideoSize { Width = 1280, Height = 720 }
        };
    }

    [TearDown]
    public async Task OnTestFinished()
    {
        var isFailed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;

        // If the test failed, take a screenshot and add it to the test report
        if (isFailed)
        {
            var testName = TestContext.CurrentContext.Test.Name;
            var safeTestName = string.Join("_", testName.Split(Path.GetInvalidFileNameChars()));
            var screenshotsDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
            Directory.CreateDirectory(screenshotsDir);
            var screenshotPath = Path.Combine(screenshotsDir, $"{safeTestName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

            await Page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath, FullPage = true });

            // Add the screenshot as a test attachment for Visual Studio
            TestContext.AddTestAttachment(screenshotPath, "Failed Screenshot");

            // Add the screenshot as an attachment for Allure
            AllureApi.AddAttachment("Failed Screenshot", "image/png", screenshotPath);
        }

        // Close the browser context
        await Context.CloseAsync();

        // If video recording is enabled, handle the video based on the test outcome
        if (Page.Video != null)
        {
            if (isFailed)
            {
                var videoPath = await Page.Video.PathAsync();
                TestContext.WriteLine($"[FAILURE VIDEO] Video of the failure saved: {videoPath}");
                TestContext.AddTestAttachment(videoPath, "Failure Video");

                // Add the video as an attachment for Allure
                AllureApi.AddAttachment("Failure Video", "video/webm", videoPath);
            }
            else
            {
                await Page.Video.DeleteAsync();
            }
        }
    }
}