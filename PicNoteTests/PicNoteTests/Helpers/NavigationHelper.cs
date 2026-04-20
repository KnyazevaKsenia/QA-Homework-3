using System;
using System.Text;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

using Assert = NUnit.Framework.Assert;

namespace SeleniumTests
{
    public class NavigationHelper : HelperBase
    {
        private string baseUrl;
        public void GoToPicNotePage()
        {
            driver.Navigate().GoToUrl(baseUrl);
        }
        public void OpenHomePage()
        {
            driver.Navigate().GoToUrl("https://picnote.ru/home");
        }
        
        public NavigationHelper(ApplicationManager manager, string baseUrl) : base(manager)
        {
            this.baseUrl = baseUrl;
        }
        
    }
}