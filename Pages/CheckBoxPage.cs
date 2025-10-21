using OpenQA.Selenium;
using System.Threading;

namespace SeleniumTests.Pages
{
    public class CheckboxPage
    {
        private readonly IWebDriver _driver;
        private readonly By _expandAllButton = By.CssSelector("button[title='Expand all']");
        private readonly By _checkbox = By.CssSelector("span.rct-checkbox");
        private readonly By _result = By.Id("result");

        public CheckboxPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void SelectAll()
        {
            // Expand all nodes
            var expandBtn = _driver.FindElement(_expandAllButton);
            expandBtn.Click();
            Thread.Sleep(500);

            // Click top-level checkbox (Home)
            var checkbox = _driver.FindElement(_checkbox);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", checkbox);
            checkbox.Click();
        }

        public string GetOutput()
        {
            var resultElem = _driver.FindElement(_result);
            return resultElem.Text.Trim();
        }
    }
}
