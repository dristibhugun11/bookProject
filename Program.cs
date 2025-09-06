using BookConsoleApp;
using System;

class Program
{
    static void Main(string[] args)
    {
        var formatter = new BookFormatter();
        var browser = new BookBrowser();

        Console.WriteLine("Enter book titles (type 'done' to finish):");
        string input;
        while ((input = Console.ReadLine())?.ToLower() != "done")
        {
            string formatted = formatter.FormatTitle(input);
            Console.WriteLine($"Formatted: {formatted}");
        }

        Console.WriteLine("\nOpening bookstore homepage...");
        browser.OpenBookstoreHomePage();

        Console.WriteLine("\nTaking screenshot...");
        string screenshotPath = "screenshot.png";
        browser.TakeScreenshot("https://books.toscrape.com/", screenshotPath);
        Console.WriteLine($"Screenshot saved to {screenshotPath}");
    }
}
