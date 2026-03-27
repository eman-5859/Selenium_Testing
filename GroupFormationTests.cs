using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
    [Order(2)] // Runs after Authentication and Proposal Approval tests
    public class GroupFormationTests
    {
        private IWebDriver _driver;
        private WebDriverWait _wait;
        private readonly string _baseUrl = "http://localhost:5222";

        [SetUp]
        public void Setup()
        {
            _driver = new EdgeDriver();
            _driver.Manage().Window.Maximize();
            // Using a mix of implicit and explicit waits for stability
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void GroupFormation_CreateJoinAndLockFlow()
        {
            // ------------------------------------------------------------
            // STEP 1: STUDENT 1 CREATES THE GROUP
            // ------------------------------------------------------------
            Login("student1@fyp.edu", "Student@123");
            _driver.Navigate().GoToUrl($"{_baseUrl}/Student/Supervisor");

            IWebElement createGroupBtn = _wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[text()='Create Group']")));
            createGroupBtn.Click();

            // Wait for success alert and extract the unique Group Code
            IWebElement successAlert = _wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            string alertText = successAlert.Text; 
            string groupCode = alertText.Split("Code:")[1].Trim();
            
            TestContext.Out.WriteLine($"[INFO] Group created. Code: {groupCode}");

            // ------------------------------------------------------------
            // STEP 2: STUDENT 2 JOINS THE GROUP
            // ------------------------------------------------------------
            LogoutAndClearSession();
            Login("student2@fyp.edu", "Student@123");
            _driver.Navigate().GoToUrl($"{_baseUrl}/Student/Supervisor");

            IWebElement joinCodeInput = _wait.Until(ExpectedConditions.ElementIsVisible(By.Name("groupCode")));
            joinCodeInput.Clear();
            joinCodeInput.SendKeys(groupCode);

            IWebElement joinBtn = _driver.FindElement(By.XPath("//button[text()='Join']"));
            joinBtn.Click();

            IWebElement joinSuccessAlert = _wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            Assert.That(joinSuccessAlert.Text.Contains("successfully"), Is.True, "Student 2 failed to join the group.");

            // ------------------------------------------------------------
            // STEP 3: STUDENT 1 LOCKS THE GROUP (Finalizing)
            // ------------------------------------------------------------
            LogoutAndClearSession();
            Login("student1@fyp.edu", "Student@123");
            _driver.Navigate().GoToUrl($"{_baseUrl}/Student/Supervisor");

            // Using 'contains' for the Lock button in case there are icons inside the button tags
            IWebElement lockGroupBtn = _wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(., 'Lock Group')]")));
            lockGroupBtn.Click();

            IWebElement lockSuccessAlert = _wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            Assert.That(lockSuccessAlert.Text.Contains("Locked"), Is.True, "Group was not locked/finalized successfully.");
            
            TestContext.Out.WriteLine("[SUCCESS] Group formation and locking verified.");
        }

        private void Login(string email, string password)
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");
            
            IWebElement emailInput = _wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Email")));
            IWebElement passwordInput = _driver.FindElement(By.Id("Password"));
            IWebElement loginButton = _driver.FindElement(By.CssSelector("button[type='submit']"));

            emailInput.Clear();
            emailInput.SendKeys(email);
            passwordInput.Clear();
            passwordInput.SendKeys(password);
            
            loginButton.Click();
            
            // Confirm login by checking URL redirect
            _wait.Until(d => d.Url.Contains("/Student", StringComparison.OrdinalIgnoreCase));
        }

        private void LogoutAndClearSession()
        {
            // This ensures the next login doesn't conflict with the previous user
            _driver.Manage().Cookies.DeleteAllCookies();
            _driver.Navigate().Refresh();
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