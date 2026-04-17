using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace Selenium_Frontend;

public class FrontendTests : IDisposable
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    private const string BaseUrl = "http://127.0.0.1:5500/index.html";

    public FrontendTests()
    {
        var options = new ChromeOptions();

        _driver = new ChromeDriver(options);
        _driver.Manage().Window.Maximize();
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
    }

    [Fact]
    public void Forside_Viser_Login()
    {
        _driver.Navigate().GoToUrl(BaseUrl);

        _wait.Until(d => d.FindElement(By.Id("app")).Displayed);

        var heading = _wait.Until(d =>
            d.FindElement(By.XPath("//div[contains(@class,'login-form')]//h2")));

        Assert.Equal("Login", heading.Text.Trim());
    }

    [Fact]
    public void Gaest_Kan_Klikke_Se_Plader_Uden_Login()
    {
        _driver.Navigate().GoToUrl(BaseUrl);

        var guestButton = _wait.Until(d =>
            d.FindElement(By.XPath("//button[contains(normalize-space(.), 'Se plader uden login')]")));

        guestButton.Click();

        var searchArtist = _wait.Until(d =>
            d.FindElement(By.XPath("//input[@placeholder='Søg efter artist...']")));

        Assert.True(searchArtist.Displayed);
    }

    [Fact]
    public void Forkert_Login_Viser_Fejlbesked()
    {
        _driver.Navigate().GoToUrl(BaseUrl);

        var username = _wait.Until(d =>
            d.FindElement(By.XPath("//input[@placeholder='Brugernavn']")));

        var password = _wait.Until(d =>
            d.FindElement(By.XPath("//input[@placeholder='Kodeord']")));

        var loginButton = _wait.Until(d =>
            d.FindElement(By.XPath("//button[contains(normalize-space(.), 'Log ind')]")));

        username.Clear();
        username.SendKeys("forkert");

        password.Clear();
        password.SendKeys("forkert");

        loginButton.Click();

        var error = _wait.Until(d =>
            d.FindElement(By.CssSelector(".error")));

        Assert.Equal("Forkert brugernavn eller kodeord", error.Text.Trim());
    }

    public void Dispose()
    {
        _driver.Quit();
        _driver.Dispose();
    }
}