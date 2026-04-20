using System;
using System.Net.Mime;
using System.Text;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Assert = NUnit.Framework.Assert;

namespace SeleniumTests
{
    public class TestBase
    {
        protected bool acceptNextAlert = true;
        protected ApplicationManager manager;
        [SetUp]
        public void SetupTest()
        {
            manager = new ApplicationManager();
        }
        
        [TearDown]
        public void TeardownTest()
        {
            manager.Stop();
        }
        
        
        
        
        
        
    }
}