using OpenQA.Selenium;
using Xunit;

namespace FrontendTests;

public class DashboardTests : BaseTest
{
    void FakeLogin()
    {
        driver.Navigate()
            .GoToUrl(
            "http://127.0.0.1:5500/index.html");

        ((IJavaScriptExecutor)driver)
            .ExecuteScript(@"

            localStorage.setItem(
            'token',
            'fake-token');

            localStorage.setItem(
            'role',
            'Admin');

            localStorage.setItem(
            'username',
            'TestUser');

        ");

        driver.Navigate()
            .GoToUrl(
            "http://127.0.0.1:5500//Dashboard.html");
    }

    [Fact]
    public void Username_Is_Displayed()
    {
        FakeLogin();

        Thread.Sleep(3000);

        Assert.Contains(
            "TestUser",
            driver.PageSource
        );
    }
    [Fact]
    public void Admin_Can_See_Create_Bin_Button()
    {
        FakeLogin();

        Thread.Sleep(3000);

        Assert.Contains(
            "Opret skraldespand",
            driver.PageSource
        );
    }
    [Fact]
    public void Clicking_CreateBin_Shows_Form()
    {
        FakeLogin();

        Thread.Sleep(2000);

        driver.FindElement(
            By.XPath(
            "//button[contains(text(),'Opret skraldespand')]"))
            .Click();

        Thread.Sleep(1000);

        Assert.Contains(
            "Ny skraldespand",
            driver.PageSource
        );
    }
    [Fact]
    public void Logout_Redirects_To_Login()
    {
        FakeLogin();

        Thread.Sleep(2000);

        driver.FindElement(
            By.XPath(
            "//button[contains(text(),'Log ud')]"))
            .Click();

        Thread.Sleep(2000);

        Assert.Contains(
            "Login",
            driver.Url
        );
    }


}