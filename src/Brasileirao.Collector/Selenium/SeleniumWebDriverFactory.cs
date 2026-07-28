using Brasileirao.Collector.Abstractions;
using Brasileirao.Collector.Configuration;
using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Remote;

namespace Brasileirao.Collector.Selenium;

public sealed class SeleniumWebDriverFactory(IOptions<CollectorOptions> options) : IWebDriverFactory
{
    public IWebDriver Create()
    {
        var chromeOptions = new ChromeOptions();
        chromeOptions.AddArguments(
            "--headless=new",
            "--no-sandbox",
            "--disable-dev-shm-usage",
            "--window-size=1920,1080");

        var remoteUrl = options.Value.SeleniumRemoteUrl;
        return string.IsNullOrWhiteSpace(remoteUrl)
            ? new ChromeDriver(chromeOptions)
            : new RemoteWebDriver(new Uri(remoteUrl), chromeOptions);
    }
}
