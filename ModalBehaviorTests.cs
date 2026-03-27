using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
    [Order(15)] // Ensure this runs first to validate the login mechanism before other tests
    public class ModalBehaviorTests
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
        public void Supervisor_CanCancelMeetingScheduling_WithoutSubmitting()
        {
            if (_driver == null || _wait == null) Assert.Fail("Driver or Wait not initialized");
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver!;

            // --- PHASE 1: LOGIN ---
            Login("supervisor1@fyp.edu", "Supervisor@123");
            
            // Navigate to the Schedule Meetings page
            _driver!.Navigate().GoToUrl($"{_baseUrl}/Supervisor/ScheduleMeetings");

            // --- PHASE 2: OPEN THE MODAL ---
            // Find and click the "Schedule New" button
            IWebElement scheduleNewBtn = _wait!.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("[data-bs-target='#scheduleModal']")));
            scheduleNewBtn.Click();

            // Wait for the modal to fully animate and become visible on screen
            IWebElement modal = _wait!.Until(ExpectedConditions.ElementIsVisible(By.Id("scheduleModal")));
            Assert.That(modal.Displayed, Is.True, "The modal failed to open when the button was clicked.");

            // Optionally type something into the form to simulate a user starting to fill it out
            _driver.FindElement(By.Name("title")).SendKeys("Mistake Meeting");

            // --- PHASE 3: CANCEL THE MODAL ---
            // Find the Cancel button inside the modal and click it
            IWebElement cancelBtn = modal.FindElement(By.XPath(".//button[text()='Cancel']"));
            js.ExecuteScript("arguments[0].click();", cancelBtn);

            // --- PHASE 4: VERIFY UI STATE ---
            // Wait for Bootstrap's closing animation to finish (the modal should become invisible)
            bool isModalHidden = _wait!.Until(ExpectedConditions.InvisibilityOfElementLocated(By.Id("scheduleModal")));
            
            Assert.That(isModalHidden, Is.True, "The modal did not close after clicking the Cancel button.");
            
            // Verify we are still on the same page and it didn't accidentally submit/refresh
            Assert.That(_driver.Url, Does.Contain("/Supervisor/ScheduleMeetings"), "The page redirected unexpectedly upon cancellation.");

            TestContext.Out.WriteLine("[SUCCESS] The UI correctly handled modal cancellation without submitting data.");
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