using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium;


namespace SeleniumTests
{
    [TestFixture]
    public class AddNoteTest : TestBase
    {
        public ApplicationManager manager;
        
        [Test]
        public void TheAddNoteTest()
        {
            manager.Navigation.OpenHomePage();
            AddNewNote();
            SetTextInterval();
            SetHandwrittenFont();
            SaveNote();
        }
        
        private void SaveNote()
        {
            manager.Driver.FindElement(By.Id("btnSavePost")).Click();
        }
        
        private void AddNewNote()
        {
            manager.Driver.FindElement(By.XPath("(.//*[normalize-space(text()) and normalize-space(.)='Здесь пока ничего нет'])[1]/following::div[1]")).Click();
            manager.Driver.Navigate().GoToUrl("https://picnote.ru/single/15-04-2026/60942");
            manager.Driver.FindElement(By.XPath("//div[@id='quillPostContent']/div/p")).Click();
        }
        
        private void SetHandwrittenFont()
        {
            manager.Driver.FindElement(By.XPath("(.//*[normalize-space(text()) and normalize-space(.)='Шрифт'])[1]/following::span[1]")).Click();
            manager.Driver.FindElement(By.XPath("(.//*[normalize-space(text()) and normalize-space(.)='Стандартный'])[2]/following::li[1]")).Click();
        }

        private void SetTextInterval()
        {
            manager.Driver.FindElement(By.XPath("(.//*[normalize-space(text()) and normalize-space(.)='Интервал'])[1]/following::*[name()='svg'][2]")).Click();
        }
        
        
        
    }
}
