\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

Week 1 Assignment

Console App + Class Library + Chrome Interaction

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

Assignment Overview

In this assignment, you will build a C# console application that uses a class library to format book titles, open a URL in Chrome using Selenium, aand take a screenshot of the page. This exercise will introduce you to:

•	Console applications

•	Class libraries

•	External packages (Selenium)

•	Basic browser automation

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

1\. Book Formatter – Console App + Class Library

•	Create a class library named BookFormatter.cs with a method FormatTitle(string title) that capitalizes each word.

•	Create a console application named BookConsoleApp that uses the class library.

•	Ask the user to enter a few book titles and print the formatted titles using the FormatTitle method.

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

2\. Open a Bookstore URL in Chrome

•	Add Selenium.WebDriver and Selenium.ChromeDriver to your solution using NuGet.

•	In the class library, create a method OpenBookstoreHomePage() that opens the URL https://books.toscrape.com/ in Chrome.

•	Call this method from the console app and keep the browser open for 5 seconds before closing it.

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

3\. Screenshot Capture of the Bookstore Page

•	Extend your class library with a method TakeScreenshot(string url, string path).

•	This method should navigate to the provided URL and save a screenshot (e.g., screenshot.png) to the specified path.

•	Trigger this method from your console app.

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

Tools and Setup Required

•	Visual Studio (2022 or later)

•	.NET 6 or .NET 8 SDK

•	Selenium.WebDriver (NuGet)

•	Selenium.Chrome.WebDriver (NuGet or manual ChromeDriver setup)

•	Google Chrome installed on your machine

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_

Deliverables

•	A Visual Studio solution containing:

o	Class Library project: BookAutomationLib

o	Console App project: BookConsoleApp

•	A screenshot image saved in the project directory

•	Code pushed to a GitHub repository with a README explaining how to run it

\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_





