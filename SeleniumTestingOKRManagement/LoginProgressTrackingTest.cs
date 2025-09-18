using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;
using NUnit.Framework;

namespace SeleniumTestingOKRManagement
{
    [TestFixture]
    public class LoginProgressTrackingTest
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private IJavaScriptExecutor js;
        public IDictionary<string, object> vars { get; private set; }

        [SetUp]
        public void SetUp()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Size = new System.Drawing.Size(1552, 832);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            js = (IJavaScriptExecutor)driver;
            vars = new Dictionary<string, object>();
        }

        [TearDown]
        public void TearDown()
        {
            driver.Dispose(); // or driver.Dispose();
        }

        [Test]
        public void LoginProgressTracking()
        {
            try
            {
                driver.Navigate().GoToUrl("http://localhost:3000/login");

                // Login
                wait.Until(d => d.FindElement(By.CssSelector(".mb-3:nth-child(1) .form-control"))).SendKeys("balajistunner08@gmail.com");
                driver.FindElement(By.CssSelector(".mb-3:nth-child(2) .form-control")).SendKeys("sunrise2025");
                driver.FindElement(By.CssSelector(".undefined:nth-child(4)")).Click();

                // Wait for dashboard or next page to load
                wait.Until(d => d.FindElement(By.CssSelector(".form-control")));

                // Enter Objective
                var objectiveInput = driver.FindElement(By.CssSelector(".form-control"));
                objectiveInput.Clear();
                objectiveInput.SendKeys("Optimize");

                // Interact with progress bar
                var progressBar = wait.Until(d => d.FindElement(By.CssSelector(".progress-bar")));
                new Actions(driver).DoubleClick(progressBar).Perform();

                // Enter progress update
                var progressInput = driver.FindElement(By.CssSelector(".form-control"));
                progressInput.Clear();
                progressInput.SendKeys("Progress 80 %");

                // Submit progress
                driver.FindElement(By.CssSelector(".btn-warning")).Click();
                driver.FindElement(By.CssSelector(".btn-outline-warning")).Click();

                
            }
            catch (NoSuchElementException ex)
            {
                Assert.Fail("Test failed due to missing element: " + ex.Message);
            }
            catch (Exception ex)
            {
                Assert.Fail("Test failed due to unexpected error: " + ex.Message);
            }
        }
    }
}
