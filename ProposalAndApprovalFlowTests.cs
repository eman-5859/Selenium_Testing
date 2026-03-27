using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.IO;

namespace FYP_Group_Project.Tests
{
    [TestFixture]
    [Order(3)] // Ensure this runs before GroupFormationTests
    public class ProposalApprovalTests
    {
        private IWebDriver? _driver;
        private WebDriverWait? _wait;
        private readonly string _baseUrl = "http://localhost:5222";
        private string _testFilePath = "";

        [SetUp]
        public void Setup()
        {
            _driver = new EdgeDriver();
            _driver.Manage().Window.Maximize();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            _testFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test_proposal.pdf");
            if (!File.Exists(_testFilePath))
            {
                File.WriteAllText(_testFilePath, "Automated Proposal Submission Content");
            }
        }

        [Test]
        public void CompleteProposalApprovalFlow()
        {
            // Fix for Warnings CS8600/CS8602: Verify nullability before proceeding
            if (_driver == null || _wait == null) Assert.Fail("Driver or Wait not initialized");
            
            // Using '!' to tell the compiler these are definitely not null now
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver!;

            // --- STEP 1: COORDINATOR OPENS PROPOSAL SLOT ---
            Login("coordinator1@fyp.edu", "Coordinator@123");
            _driver!.Navigate().GoToUrl($"{_baseUrl}/Coordinator/ManageTemplates");

            IWebElement proposalCard = _wait!.Until(ExpectedConditions.ElementIsVisible(
                By.XPath("//div[contains(., 'Proposal Phase') and contains(@class, 'card')]")));
            
            IWebElement activeCheck = proposalCard.FindElement(By.Name("isActive"));
            if (!activeCheck.Selected) 
            {
                js.ExecuteScript("arguments[0].click();", activeCheck);
            }
            
            js.ExecuteScript("arguments[0].click();", proposalCard.FindElement(By.XPath(".//button[contains(., 'Save')]")));
            LogoutAndClearSession();

            // --- STEP 2: STUDENT SUBMITS PROPOSAL ---
            Login("student1@fyp.edu", "Student@123");
            _driver!.Navigate().GoToUrl($"{_baseUrl}/Student/Supervisor");

            IWebElement supervisorDrop = _wait!.Until(ExpectedConditions.ElementIsVisible(By.Name("SupervisorId")));
            new SelectElement(supervisorDrop).SelectByIndex(1);

            _driver!.FindElement(By.Name("Title")).SendKeys("AI Process Automation");
            _driver!.FindElement(By.Name("Domain")).SendKeys("Software Engineering");
            _driver!.FindElement(By.Name("Framework")).SendKeys("Selenium");
            
            _driver!.FindElement(By.Name("ProposalDocument")).SendKeys(_testFilePath);

            IWebElement submitBtn = _driver!.FindElement(By.XPath("//button[text()='Submit Application']"));
            js.ExecuteScript("arguments[0].click();", submitBtn);
            
            _wait!.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            LogoutAndClearSession();

            // --- STEP 3: SUPERVISOR APPROVES VIA MANAGE GROUPS ---
            Login("supervisor1@fyp.edu", "Supervisor@123");
            
            _driver!.Navigate().GoToUrl($"{_baseUrl}/Supervisor/ManageGroups");

            // Refined XPath targeting the 'Action Required' badge and the Approve button form
            By approveBtnLocator = By.XPath("//div[contains(@class, 'card') and .//span[contains(text(), 'Action Required')]]//form[contains(@action, 'ApproveProposal')]//button[contains(@class, 'btn-success')]");

            IWebElement approveBtn = _wait!.Until(ExpectedConditions.ElementToBeClickable(approveBtnLocator));

            js.ExecuteScript("arguments[0].scrollIntoView(true);", approveBtn);
            js.ExecuteScript("arguments[0].click();", approveBtn);

            // Verify success alert using the TempData message location
            IWebElement successAlert = _wait!.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".alert-success")));
            Assert.That(successAlert.Text, Does.Contain("successfully").IgnoreCase.Or.Contain("Approved").IgnoreCase);
            
            TestContext.Out.WriteLine("[INFO] Proposal approved successfully via Manage Groups.");
        }

        private void Login(string email, string password)
        {
            if (_driver == null || _wait == null) return;
            
            _driver.Navigate().GoToUrl($"{_baseUrl}/Account/Login");
            _wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Email"))).SendKeys(email);
            _driver.FindElement(By.Id("Password")).SendKeys(password);
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            
            // Lambda check for dashboard redirect to avoid missing 'Or' helper
            _wait.Until(d => d.Url.Contains("/Supervisor", StringComparison.OrdinalIgnoreCase) || 
                             d.Url.Contains("/Student", StringComparison.OrdinalIgnoreCase) || 
                             d.Url.Contains("/Coordinator", StringComparison.OrdinalIgnoreCase));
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