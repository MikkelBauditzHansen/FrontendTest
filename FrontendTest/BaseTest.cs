using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace FrontendTests;

public class BaseTest : IDisposable
{
    protected IWebDriver driver;
    protected WebDriverWait wait;

    public BaseTest()
    {
        var options = new ChromeOptions();

        options.AddArgument("--start-maximized");

        driver = new ChromeDriver(options);

        wait = new WebDriverWait(
            driver,
            TimeSpan.FromSeconds(10)
        );
    }

    public void Dispose()
    {
        driver.Quit();
        driver.Dispose();
    }
}