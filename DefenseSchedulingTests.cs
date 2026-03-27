using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
    [Order(5)] // Runs after Authentication, Proposal Approval, and Group Formation tests
    public class DefenseSchedulingTests
    {
        private IWebDriver? _driver;
        private WebDriverWait? _wait;
        private readonly string _baseUrl = "http://localhost:5222";

        [SetUp]
        public void Setup()
        {
            _driver = new EdgeDriver();
            _driver.Manage().Window.Maximize();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
        }

        [Test]
        public void CoordinatorSchedulesProposalDefense()
        {
            if (_driver == null || _wait == null) Assert.Fail("Driver or Wait not initialized");
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver!;

            // --- PHASE 1: LOGIN ---
            Login("coordinator1@fyp.edu", "Coordinator@123");
            
            _driver!.Navigate().GoToUrl($"{_baseUrl}/Coordinator/ScheduleDefense");

            // --- PHASE 2: FILL THE DYNAMIC FORM ---
            
            // 1. Select Defense Type
            IWebElement typeDropdown = _wait!.Until(ExpectedConditions.ElementToBeClickable(By.Id("defenseType")));
            new SelectElement(typeDropdown).SelectByValue("Proposal");

            // 2. Wait for AJAX to enable Project Select, then pick a group
            _wait!.Until(d => d.FindElement(By.Id("projectSelect")).Enabled);
            IWebElement projectDropdown = _driver!.FindElement(By.Id("projectSelect"));
            new SelectElement(projectDropdown).SelectByIndex(1);

            // 3. Smart Date Calculation: Guarantee a Weekday
            DateTime futureDate = DateTime.Now.AddDays(1);
            while (futureDate.DayOfWeek == DayOfWeek.Saturday || futureDate.DayOfWeek == DayOfWeek.Sunday)
            {
                futureDate = futureDate.AddDays(1); // Keep adding days until it is a weekday
            }
            string dateString = futureDate.ToString("yyyy-MM-dd");

            // Inject the date and fire the change event for fetchSlots()
            IWebElement dateInput = _driver!.FindElement(By.Id("dateSelect"));
            js.ExecuteScript($"arguments[0].value = '{dateString}'; arguments[0].dispatchEvent(new Event('change', {{ bubbles: true }}));", dateInput);

            // 4. Wait for AJAX to enable the Time Select dropdown
            _wait!.Until(d => d.FindElement(By.Id("timeSelect")).Enabled);
            IWebElement timeDropdown = _driver!.FindElement(By.Id("timeSelect"));
            new SelectElement(timeDropdown).SelectByIndex(1);

            // 5. Submit the form
            IWebElement confirmBtn = _driver!.FindElement(By.XPath("//button[contains(., 'Confirm Schedule')]"));
            js.ExecuteScript("arguments[0].click();", confirmBtn);

            // --- PHASE 3: VERIFY SUCCESS ---
            IWebElement successAlert = _wait!.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            Assert.That(successAlert.Text, Does.Contain("successfully").IgnoreCase.Or.Contain("scheduled").IgnoreCase);
            
            TestContext.Out.WriteLine($"[SUCCESS] Coordinator scheduled Proposal Defense for {dateString}.");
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