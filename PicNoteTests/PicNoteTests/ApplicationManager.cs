using System.Text;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumTests
{
    public class ApplicationManager
    {
        private IWebDriver driver;
        private StringBuilder verificationErrors;
        private string baseUrl;
        
        private LoginHelper loginHelper;
        private NavigationHelper navigationHelper;
        
        public ApplicationManager()
        {
            driver = new ChromeDriver(@"C:\Users\kn_ks\Desktop\3rd\Testing\chromedriver_win32");
            baseUrl = "https://picnote.ru/";
            verificationErrors = new StringBuilder();
            loginHelper = new LoginHelper(this);
            navigationHelper = new NavigationHelper(this, baseUrl);
            
        }
        
        public void Stop()	
        {
            driver.Quit();
        }
        
        public IWebDriver Driver
        {
            get
            {
                return driver;
            }
        }
        
        public NavigationHelper Navigation
        {
            get
            {
                return navigationHelper;
            }
        }
        
        public LoginHelper Auth
        {
            get
            {
                return loginHelper;
            }
        }
    }
}