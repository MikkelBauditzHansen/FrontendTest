using OpenQA.Selenium;
using Xunit;

namespace FrontendTests;

public class LoginTests : BaseTest
{
    [Fact]
    public void Login_With_Invalid_User_Shows_Error()
    {
        driver.Navigate().GoToUrl(
            "http://127.0.0.1:5500/index.html"
        );

        driver.FindElement(
            By.Id("usernameInput"))
            .SendKeys("forkert");

        driver.FindElement(
            By.Id("passwordInput"))
            .SendKeys("forkert");

        driver.FindElement(
            By.Id("loginButton"))
            .Click();

        Thread.Sleep(2000);

        var text =
            driver.PageSource;

        Assert.Contains(
            "Invalid username or password",
            text
        );
    }
    [Fact]
    public void Login_With_Valid_User_Should_Go_To_Dashboard()
    {
        driver.Navigate().GoToUrl(
            "http://127.0.0.1:5500/index.html"
        );

        driver.FindElement(
            By.Id("usernameInput"))
            .SendKeys("admin");

        driver.FindElement(
            By.Id("passwordInput"))
            .SendKeys("1234");

        driver.FindElement(
            By.Id("loginButton"))
            .Click();

        Thread.Sleep(3000);

        Assert.Contains(
            "Dashboard",
            driver.Url
        );
    }
}