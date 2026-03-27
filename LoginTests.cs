using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
    [Order(10)] // Ensure this runs first to validate the login mechanism before other tests
    public class LoginTests
    {
        private IWebDriver? _driver;
        private WebDriverWait? _wait;
        private readonly string _baseUrl = "http://localhost:5222";

        [SetUp]
        public void Setup()
        {
            _driver = new EdgeDriver();
            _driver.Manage().Window.Maximize();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void InvalidCredentials_ShouldBlockLoginAndShowError()
        {
            if (_driver == null || _wait == null) Assert.Fail("Driver or Wait not initialized");

            // --- PHASE 1: NAVIGATE TO LOGIN ---
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");

            // --- PHASE 2: ENTER INVALID CREDENTIALS ---
            IWebElement emailInput = _wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Email")));
            emailInput.Clear();
            emailInput.SendKeys("invalid_fake_user@fyp.edu");

            IWebElement passwordInput = _driver.FindElement(By.Id("Password"));
            passwordInput.Clear();
            passwordInput.SendKeys("WrongPassword123!");

            // --- PHASE 3: SUBMIT FORM ---
            IWebElement loginButton = _driver.FindElement(By.CssSelector("button[type='submit']"));
            loginButton.Click();

            // --- PHASE 4: VERIFY LOGIN FAILED ---
            // 1. Verify we are still on the login page (URL hasn't changed to a dashboard)
            Assert.That(_driver.Url, Does.Contain("/Account/Login"), "The user was redirected, meaning the login incorrectly succeeded.");

            // 2. Verify the validation error summary appears (the 'text-danger' class used in your HTML)
            IWebElement validationError = _wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".validation-summary-errors, .text-danger")));
            
            // Assuming your backend sends back a standard Identity error like "Invalid login attempt"
            Assert.That(validationError.Displayed, Is.True, "Error message was not displayed to the user.");
            Assert.That(validationError.Text, Is.Not.Empty, "Error message container was empty.");

            TestContext.Out.WriteLine("[SUCCESS] Invalid credentials correctly blocked login and displayed an error.");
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