using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
    [Order(8)] // Runs after Authentication, Proposal Approval, and Group Formation tests
    public class UserManagementTests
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
        public void CoordinatorCreatesExternalEvaluator()
        {
            if (_driver == null || _wait == null) Assert.Fail("Driver or Wait not initialized");
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver!;

            // Generate a unique username so the test doesn't fail on consecutive runs
            string uniqueUsername = $"ext_eval_{DateTime.Now.Ticks}";

            // --- PHASE 1: LOGIN AS COORDINATOR ---
            Login("coordinator1@fyp.edu", "Coordinator@123");
            
            // Navigate directly to the User Admin page
            _driver!.Navigate().GoToUrl($"{_baseUrl}/Coordinator/UserAdmin");

            // --- PHASE 2: FILL THE USER CREATION FORM ---
            
            // 1. Enter Full Name
            IWebElement nameInput = _wait!.Until(ExpectedConditions.ElementIsVisible(By.Name("fullName")));
            nameInput.SendKeys("Dr. External Reviewer");

            // 2. Select Evaluator Type ("External")
            IWebElement roleDropdown = _driver!.FindElement(By.Name("evaluatorType"));
            new SelectElement(roleDropdown).SelectByValue("External");

            // 3. Enter Unique Username
            _driver!.FindElement(By.Name("username")).SendKeys(uniqueUsername);

            // 4. Enter Password
            _driver!.FindElement(By.Name("password")).SendKeys("Evaluator@123");

            // --- PHASE 3: SUBMIT FORM ---
            IWebElement submitBtn = _driver!.FindElement(By.XPath("//button[@type='submit' and contains(., 'Create Evaluator Account')]"));
            js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", submitBtn);
            js.ExecuteScript("arguments[0].click();", submitBtn);

            // --- PHASE 4: VERIFY SUCCESS ---
            IWebElement successAlert = _wait!.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            Assert.That(successAlert.Text, Does.Contain("successfully").IgnoreCase.Or.Contain("created").IgnoreCase);

            TestContext.Out.WriteLine($"[SUCCESS] Created External Evaluator account with username: {uniqueUsername}");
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