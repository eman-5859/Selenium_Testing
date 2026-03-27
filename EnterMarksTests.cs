using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
    [Order(7)] // Runs after Authentication, Proposal Approval, and Group Formation tests
    public class EnterMarksTests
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
        public void CoordinatorEntersInitialDefenseMarks()
        {
            if (_driver == null || _wait == null) Assert.Fail("Driver or Wait not initialized");
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver!;

            // --- PHASE 1: LOGIN AS COORDINATOR ---
            Login("coordinator1@fyp.edu", "Coordinator@123");
            
            // Navigate directly to the Marks Management page
            _driver!.Navigate().GoToUrl($"{_baseUrl}/Coordinator/EnterResult");

            // --- PHASE 2: ENTER SCORE FOR INITIAL DEFENSE ---
            // XPath logic: Find the form that contains a hidden input with value='Initial', 
            // then find the number input named 'score' inside that specific form.
            By scoreInputLocator = By.XPath("//form[.//input[@value='Initial']]//input[@name='score']");
            
            IWebElement scoreInput = _wait!.Until(ExpectedConditions.ElementIsVisible(scoreInputLocator));

            // Scroll into view just in case it's lower on the page
            js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", scoreInput);

            // Enter a valid score (Max is 15 based on the HTML constraints)
            scoreInput.Clear();
            scoreInput.SendKeys("14");

            // Find the submit button within the exact same form and click it
            By submitBtnLocator = By.XPath("//form[.//input[@value='Initial']]//button[@type='submit']");
            IWebElement submitBtn = _driver!.FindElement(submitBtnLocator);
            
            js.ExecuteScript("arguments[0].click();", submitBtn);

            // --- PHASE 3: VERIFY SUCCESS ---
            // Wait for the success alert to render
            IWebElement successAlert = _wait!.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            
            // Verify the alert contains a success confirmation
            Assert.That(successAlert.Text, Does.Contain("successfully").IgnoreCase.Or.Contain("saved").IgnoreCase);

            TestContext.Out.WriteLine("[SUCCESS] Coordinator successfully entered marks for the Initial Defense.");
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