using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
   [Order(4)] // Runs after Authentication, Proposal Approval, Group Formation, Defense Scheduling, and Enter Marks tests
    public class MeetingCoordinationTests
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
        public void SupervisorSchedulesMeeting_StudentVerifiesEvent()
        {
            if (_driver == null || _wait == null) Assert.Fail("Driver or Wait not initialized");
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver!;

            string meetingTitle = "Sprint Sync - " + DateTime.Now.Ticks;
            string meetingLocation = "Software Engineering Lab 1";

            // --- PHASE 1: SUPERVISOR SCHEDULES THE MEETING ---
            Login("supervisor1@fyp.edu", "Supervisor@123");
            
            _driver!.Navigate().GoToUrl($"{_baseUrl}/Supervisor/ScheduleMeetings");

            IWebElement scheduleNewBtn = _wait!.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("[data-bs-target='#scheduleModal']")));
            scheduleNewBtn.Click();

            IWebElement groupSelect = _wait!.Until(ExpectedConditions.ElementIsVisible(By.Name("groupId")));
            new SelectElement(groupSelect).SelectByIndex(1);

            _driver!.FindElement(By.Name("title")).SendKeys(meetingTitle);

            // FIX: Set a valid date in the future and use JS to bypass the browser's datetime mask
            // We add 2 days to the current date to ensure it is always in the future
            DateTime futureDate = DateTime.Now.AddDays(2); 
            string formattedDate = futureDate.ToString("yyyy-MM-ddTHH:mm");
            
            IWebElement dateInput = _driver!.FindElement(By.Name("meetingDate"));
            js.ExecuteScript($"arguments[0].value = '{formattedDate}';", dateInput);

            _driver!.FindElement(By.Name("location")).SendKeys(meetingLocation);

            IWebElement confirmBtn = _driver!.FindElement(By.XPath("//button[text()='Confirm']"));
            js.ExecuteScript("arguments[0].click();", confirmBtn);

            _wait!.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            LogoutAndClearSession();

            // --- PHASE 2: STUDENT VERIFIES THE MEETING ---
            Login("student1@fyp.edu", "Student@123");

            _driver!.Navigate().GoToUrl($"{_baseUrl}/Student/UpcomingEvents");

            IWebElement meetingRow = _wait!.Until(ExpectedConditions.ElementIsVisible(
                By.XPath($"//td[contains(text(), '{meetingTitle}')]")));

            Assert.That(meetingRow.Displayed, Is.True, "The scheduled meeting was not found on the Student dashboard.");
            TestContext.Out.WriteLine("SUCCESS: Meeting Coordination Flow Verified.");
        }

        private void Login(string email, string password)
        {
            if (_driver == null || _wait == null) return;
            
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");
            _wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Email"))).SendKeys(email);
            _driver.FindElement(By.Id("Password")).SendKeys(password);
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            
            _wait.Until(d => d.Url.Contains("/Supervisor", StringComparison.OrdinalIgnoreCase) || 
                             d.Url.Contains("/Student", StringComparison.OrdinalIgnoreCase));
        }

        private void LogoutAndClearSession()
        {
            if (_driver == null) return;
            _driver.Manage().Cookies.DeleteAllCookies();
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");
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