using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
[Order(1)] // Runs first
    public class AuthenticationTests
    {
        // Added '?' to handle nullable warnings
        private IWebDriver? _driver;
        private WebDriverWait? _wait;
        
        private readonly string _baseUrl = "http://localhost:5222"; 

        [SetUp]
        public void Setup()
        {
            _driver = new EdgeDriver(); 
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        [TestCase("student1@fyp.edu", "Student@123", "/Student")]
        [TestCase("supervisor1@fyp.edu", "Supervisor@123", "/Supervisor")]
        [TestCase("coordinator1@fyp.edu", "Coordinator@123", "/Coordinator")]
        [TestCase("hod@fyp.edu", "Hod@123", "/HOD")]
        public void Login_WithValidCredentials_RedirectsToRoleDashboard(string email, string password, string expectedRouteFragment)
        {
            // Ensure driver and wait aren't null before proceeding
            if (_driver == null || _wait == null) throw new InvalidOperationException("Driver was not initialized.");

            // 1. Navigate to the Login Page
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");

            // 2. Locate elements
            IWebElement emailInput = _driver.FindElement(By.Id("Email"));
            IWebElement passwordInput = _driver.FindElement(By.Id("Password"));
            IWebElement loginButton = _driver.FindElement(By.CssSelector("button[type='submit']"));

            // 3. Enter credentials 
            emailInput.Clear();
            emailInput.SendKeys(email);
            
            passwordInput.Clear();
            passwordInput.SendKeys(password);

            // 4. Submit the form
            loginButton.Click();

            // 5. Verify redirection
            bool isRedirected = _wait.Until(d => d.Url.Contains(expectedRouteFragment, StringComparison.OrdinalIgnoreCase));
            
            // FIX: NUnit 4 uses Assert.That instead of Assert.IsTrue
            Assert.That(isRedirected, Is.True, $"User '{email}' was not redirected to a URL containing '{expectedRouteFragment}' after login.");

            // 6. TAKE SCREENSHOT UPON SUCCESSFUL LOGIN
            TakeScreenshot(expectedRouteFragment.Replace("/", "")); 
        }

        private void TakeScreenshot(string roleName)
        {
            try
            {
                // FIX: Use pattern matching to safely handle the cast and null check
                if (_driver is ITakesScreenshot screenshotDriver)
                {
                    Screenshot screenshot = screenshotDriver.GetScreenshot();

                    string workDirectory = TestContext.CurrentContext.WorkDirectory;
                    string screenshotsDirectory = Path.Combine(workDirectory, "Screenshots");
                    
                    if (!Directory.Exists(screenshotsDirectory))
                    {
                        Directory.CreateDirectory(screenshotsDirectory);
                    }

                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    string fileName = $"{roleName}_Dashboard_{timestamp}.png";
                    string fullPath = Path.Combine(screenshotsDirectory, fileName);

                    screenshot.SaveAsFile(fullPath);
                    
                    // FIX: Use TestContext.Out.WriteLine to satisfy NUnit1033
                    TestContext.Out.WriteLine($"Screenshot saved successfully at: {fullPath}");
                }
            }
            catch (Exception ex)
            {
                // FIX: Use TestContext.Out.WriteLine to satisfy NUnit1033
                TestContext.Out.WriteLine($"Failed to take screenshot for {roleName}. Error: {ex.Message}");
            }
        }

        [TearDown]
        public void Teardown()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
            }
        }
    }
}