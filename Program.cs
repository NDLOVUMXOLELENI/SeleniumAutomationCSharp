using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumTests.Models;
using SeleniumTests.Pages;

namespace SeleniumTests.Tests
{
    class Program
    {
        static void Main(string[] args)
        {
            var testCases = new List<FormTestCase>
            {
                new FormTestCase
                {
                    PageType = "TextBox",
                    PageUrl = "https://demoqa.com/text-box",
                    Name = "Mxoleleni Ndlovu",
                    Email = "mxoleleni@example.com",
                    ExpectedOutputContains = "Mxoleleni Ndlovu"
                },
                new FormTestCase
                {
                    PageType = "Checkbox",
                    PageUrl = "https://demoqa.com/checkbox",
                    ExpectedOutputContains = "You have selected"
                }
            };

            var options = new ChromeOptions();
            using var driver = new ChromeDriver(options);
            driver.Manage().Window.Maximize();

            foreach (var testCase in testCases)
            {
                Console.WriteLine($"\n===== Running Test: {testCase.PageType} =====");
                driver.Navigate().GoToUrl(testCase.PageUrl);
                System.Threading.Thread.Sleep(1500);

                string actualOutput = "";

                try
                {
                    if (testCase.PageType == "TextBox")
                    {
                        var page = new TextBoxPage(driver);
                        page.EnterName(testCase.Name!);
                        page.EnterEmail(testCase.Email!);
                        page.Submit();
                        System.Threading.Thread.Sleep(1500);
                        actualOutput = page.GetOutput();
                    }
                    else if (testCase.PageType == "Checkbox")
                    {
                        var page = new CheckboxPage(driver);
                        page.SelectAll();
                        System.Threading.Thread.Sleep(1500);
                        actualOutput = page.GetOutput();
                    }

                    Console.WriteLine("Page output:\n" + actualOutput);

                    if (actualOutput.Contains(testCase.ExpectedOutputContains ?? ""))
                        Console.WriteLine("✅ Test Passed\n");
                    else
                        Console.WriteLine("❌ Test Failed\n");
                }
                catch (NoSuchElementException e)
                {
                    Console.WriteLine($"⚠ Element not found on {testCase.PageUrl}: {e.Message}\n");
                }
            }

            driver.Quit();
        }
    }
}
