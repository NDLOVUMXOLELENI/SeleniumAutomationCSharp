using OpenQA.Selenium;
using System.Threading;

namespace SeleniumTests.Pages
{
    public class TextBoxPage
    {
        private readonly IWebDriver _driver;
        private readonly By _nameField = By.Id("userName");
        private readonly By _emailField = By.Id("userEmail");
        private readonly By _submitButton = By.Id("submit");
        private readonly By _outputBox = By.Id("output");

        public TextBoxPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void EnterName(string name)
        {
            _driver.FindElement(_nameField).SendKeys(name);
        }

        public void EnterEmail(string email)
        {
            _driver.FindElement(_emailField).SendKeys(email);
        }

        public void Submit()
        {
            var submitBtn = _driver.FindElement(_submitButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", submitBtn);
            Thread.Sleep(500);
            submitBtn.Click();
        }

        public string GetOutput()
        {
            var output = _driver.FindElement(_outputBox);
            return output.Text.Trim();
        }
    }
}
