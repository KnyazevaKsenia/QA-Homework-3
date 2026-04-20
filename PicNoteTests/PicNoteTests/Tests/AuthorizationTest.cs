using System;
using System.Text;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

using Assert = NUnit.Framework.Assert;

namespace SeleniumTests
{
    [TestFixture]
    public class AuthorizationTest : TestBase
    {
        private ApplicationManager manager;
        [Test]
        public void TheAuthorizationTest(AccountData account)
        {
            manager.Navigation.GoToPicNotePage();
            manager.Auth.Login(account);
        }
    }
}
