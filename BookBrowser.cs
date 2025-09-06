using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookConsoleApp
{
    public class BookBrowser
    {

        public void OpenBookstoreHomePage()
        {
            using IWebDriver driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://books.toscrape.com/");
            Thread.Sleep(5000);
            driver.Quit();
        }

        public void TakeScreenshot(string url, string path)
        {
            using IWebDriver driver = new ChromeDriver();
            driver.Navigate().GoToUrl(url);
            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            screenshot.SaveAsFile(path); // No need for ScreenshotImageFormat
            driver.Quit();
        }

    }
}



