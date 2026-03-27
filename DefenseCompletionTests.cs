using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
    [Order(6)] // Runs after Authentication, Proposal Approval, and Group Formation tests
    public class DefenseCompletionTests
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
        public void CoordinatorMarksDefenseAsCompleted()
        {
            if (_driver == null || _wait == null) Assert.Fail("Driver or Wait not initialized");
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver!;

            // --- PHASE 1: LOGIN AS COORDINATOR ---
            Login("coordinator1@fyp.edu", "Coordinator@123");
            
            // Navigate directly to the Schedule Defense page where the list is located
            _driver!.Navigate().GoToUrl($"{_baseUrl}/Coordinator/ScheduleDefense");

            // --- PHASE 2: LOCATE AND CLICK THE COMPLETE BUTTON ---
            // We use XPath to find the first available button with the title "Mark as Completed"
            By completeBtnLocator = By.XPath("//button[@title='Mark as Completed']");
            
            // Wait until the button is clickable
            IWebElement completeBtn = _wait!.Until(ExpectedConditions.ElementToBeClickable(completeBtnLocator));

            // Scroll the element into the center of the view to avoid intercept errors
            js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", completeBtn);
            
            // Use JavaScript to click the button (bypasses any potential UI overlays)
            js.ExecuteScript("arguments[0].click();", completeBtn);

            // --- PHASE 3: VERIFY SUCCESS ---
            // Wait for the success alert to render on the page
            IWebElement successAlert = _wait!.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            
            // Assert that the message confirms completion
            Assert.That(successAlert.Text, Does.Contain("successfully").IgnoreCase.Or.Contain("Complet").IgnoreCase);

            TestContext.Out.WriteLine("[SUCCESS] Coordinator successfully marked a scheduled defense as completed.");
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