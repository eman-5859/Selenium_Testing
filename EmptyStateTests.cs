using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
    [Order(13)] // Ensure this runs first to validate the login mechanism before other tests
    public class EmptyStateTests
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
        public void NewSupervisorSeesEmptyStates_ManageGroups()
        {
            if (_driver == null || _wait == null) Assert.Fail("Driver or Wait not initialized");

            // --- PHASE 1: LOGIN AS SUPERVISOR 2 ---
            // Using the validated credentials provided to ensure successful login
            Login("supervisor2@fyp.edu", "Supervisor@123");
            
            // --- PHASE 2: NAVIGATE TO MANAGE GROUPS ---
            _driver.Navigate().GoToUrl($"{_baseUrl}/Supervisor/ManageGroups");

            // --- PHASE 3: VERIFY THE EMPTY STATE RENDERED PROPERLY ---
            // 1. Ensure the page actually loaded without throwing a 500 Internal Server Error (NullReferenceException)
            Assert.That(_driver.PageSource, Does.Not.Contain("NullReferenceException"), "The page crashed with a null reference exception!");
            Assert.That(_driver.PageSource, Does.Not.Contain("An unhandled exception occurred"), "The page crashed instead of handling the empty state.");

            // 2. Find the element that displays the empty state message.
            IWebElement pageBody = _wait.Until(ExpectedConditions.ElementIsVisible(By.TagName("body")));
            
            Assert.That(pageBody.Text, Does.Contain("No Groups").IgnoreCase.Or.Contain("No assigned").IgnoreCase.Or.Contain("No approved"), 
                "The empty state message was not found on the page.");

            TestContext.Out.WriteLine("[SUCCESS] The Manage Groups page gracefully handled a supervisor with zero assigned groups.");
        }

        private void Login(string email, string password)
        {
            if (_driver == null || _wait == null) return;
            
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");
            _wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Email"))).SendKeys(email);
            _driver.FindElement(By.Id("Password")).SendKeys(password);
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            
            _wait.Until(d => d.Url.Contains("/Supervisor", StringComparison.OrdinalIgnoreCase));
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