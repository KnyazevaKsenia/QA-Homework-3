using OpenQA.Selenium;

namespace SeleniumTests
{
    public class LoginHelper : HelperBase
    {
        public LoginHelper(ApplicationManager manager)
            : base(manager)
        {
        }
        
        public void Login(AccountData accountData)
        {
            driver.FindElement(By.Id("email")).Clear();
            driver.FindElement(By.Id("email")).SendKeys(accountData.Username);
            driver.FindElement(By.Id("header-password")).SendKeys(accountData.Password);
            driver.FindElement(By.Id("email")).SendKeys(accountData.Username);
            driver.FindElement(By.Id("header-password")).Click();
            driver.FindElement(By.Id("header-password")).SendKeys(accountData.Password);
            driver.FindElement(By.XPath("//button[@type='submit']")).Click();
        }
    }
}