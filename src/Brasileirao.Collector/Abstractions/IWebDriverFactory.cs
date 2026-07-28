using OpenQA.Selenium;

namespace Brasileirao.Collector.Abstractions;

public interface IWebDriverFactory
{
    IWebDriver Create();
}
