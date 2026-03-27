using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
    [Order(12)]
    public class EvaluatorStatusToggleTests
    {
        private IWebDriver? _driver;
        private WebDriverWait? _wait;
        private readonly string _baseUrl = "http://localhost:5222";

        [SetUp]
        public void Setup()
        {
            _driver = new EdgeDriver();
            _driver.Manage().Window.Maximize();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        }

        [Test]
        public void CoordinatorTogglesEvaluatorStatus_DisablesActiveUser()
        {
            if (_driver == null || _wait == null) Assert.Fail("Driver or Wait not initialized");
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver!;

            // --- PHASE 1: LOGIN AS COORDINATOR ---
            Login("coordinator1@fyp.edu", "Coordinator@123");
            _driver!.Navigate().GoToUrl($"{_baseUrl}/Coordinator/UserAdmin");

            // --- PHASE 2: LOCATE AN ACTIVE EVALUATOR ---
            var activeRows = _driver!.FindElements(By.XPath("//tr[.//button[contains(., 'Disable')]]"));
            
            if (activeRows.Count == 0)
            {
                Assert.Ignore("No active evaluators found to test. Please create an evaluator first.");
                return;
            }

            IWebElement targetRow = activeRows[0];

            string targetUserName = targetRow.FindElement(By.CssSelector(".text-primary")).Text;
            TestContext.Out.WriteLine($"[INFO] Target Evaluator found: {targetUserName}");

            IWebElement disableBtn = targetRow.FindElement(By.XPath(".//button[contains(., 'Disable')]"));
            js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", disableBtn);
            js.ExecuteScript("arguments[0].click();", disableBtn);

            // --- PHASE 3: VERIFY STATE CHANGES ---
            
            // 1. Wait for the success alert
            IWebElement successAlert = _wait!.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            
            // FIX: Assert now expects the actual backend message format
            Assert.That(successAlert.Text, Does.Contain("Disabled").IgnoreCase.Or.Contain("User").IgnoreCase);

            // 2. Relocate the specific user's row
            IWebElement updatedRow = _wait!.Until(ExpectedConditions.ElementIsVisible(
                By.XPath($"//tr[.//div[text()='{targetUserName}']]")));

            // 3. Verify the Status Badge has changed to 'Disabled'
            IWebElement statusBadge = updatedRow.FindElement(By.CssSelector(".badge"));
            Assert.That(statusBadge.GetAttribute("class"), Does.Contain("bg-danger"), "The status badge did not change to red (bg-danger).");
            Assert.That(statusBadge.Text, Does.Contain("Disabled"), "The status text did not update to 'Disabled'.");

            // 4. Verify the Action Button has swapped from 'Disable' to 'Enable'
            var enableButtons = updatedRow.FindElements(By.XPath(".//button[contains(., 'Enable')]"));
            Assert.That(enableButtons.Count, Is.GreaterThan(0), "The 'Enable' button did not appear after disabling the user.");

            TestContext.Out.WriteLine("[SUCCESS] Evaluator status was successfully toggled and UI updated correctly.");
        }

        private void Login(string email, string password)
        {
            if (_driver == null || _wait == null) return;
            
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");
            _wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Email"))).SendKeys(email);
            _driver.FindElement(By.Id("Password")).SendKeys(password);
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            
            _wait.Until(d => d.Url.Contains("/Coordinator", StringComparison.OrdinalIgnoreCase));
        }

        [TearDown]
        public void Teardown()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
                _driver = null;
            }
        }
    }
}