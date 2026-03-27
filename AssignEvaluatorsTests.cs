using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
    [Order(10)] // Runs after Authentication, Proposal Approval, and Group Formation tests
    public class AssignEvaluatorsTests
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
        public void CoordinatorAssignsEvaluatorsToGroup()
        {
            if (_driver == null || _wait == null) Assert.Fail("Driver or Wait not initialized");
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver!;

            // --- PHASE 1: LOGIN AS COORDINATOR ---
            Login("coordinator1@fyp.edu", "Coordinator@123");
            
            // Navigate directly to the Assign Groups page
            _driver!.Navigate().GoToUrl($"{_baseUrl}/Coordinator/AssignGroups");

            // --- PHASE 2: SELECT EVALUATORS ---
            // 1. Find the Internal Evaluator dropdown and select the first available user (Index 1)
            IWebElement internalDropdown = _wait!.Until(ExpectedConditions.ElementIsVisible(By.Name("internalId")));
            new SelectElement(internalDropdown).SelectByIndex(1);

            // 2. Find the External Evaluator dropdown and select the first available user (Index 1)
            IWebElement externalDropdown = _driver!.FindElement(By.Name("externalId"));
            new SelectElement(externalDropdown).SelectByIndex(1);

            // --- PHASE 3: SUBMIT THE FORM ---
            // Find the Assign button in the table and click it
            IWebElement assignBtn = _driver!.FindElement(By.XPath("//button[@type='submit' and text()='Assign']"));
            js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", assignBtn);
            js.ExecuteScript("arguments[0].click();", assignBtn);

            // --- PHASE 4: VERIFY SUCCESS ---
            // Wait for the success alert to render
            IWebElement successAlert = _wait!.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            
            // Assert that the message confirms assignment
            Assert.That(successAlert.Text, Does.Contain("successfully").IgnoreCase.Or.Contain("assign").IgnoreCase);

            TestContext.Out.WriteLine("[SUCCESS] Coordinator successfully assigned Internal and External Evaluators to the group.");
        }

        private void Login(string email, string password)
        {
            if (_driver == null || _wait == null) return;
            
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");
            _wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Email"))).SendKeys(email);
            _driver.FindElement(By.Id("Password")).SendKeys(password);
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            
            // Wait until the dashboard loads to confirm login success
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