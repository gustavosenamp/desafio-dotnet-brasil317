using Brasileirao.Collector.Abstractions;
using Brasileirao.Collector.Configuration;
using Brasileirao.Collector.Models;
using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Brasileirao.Collector.Selenium;

public sealed class SeleniumStandingsPageReader(
    IWebDriverFactory driverFactory,
    IOptions<CollectorOptions> options) : IStandingsPageReader
{
    private static readonly By TableRowsSelector = By.CssSelector("table tbody tr");
    private static readonly By CellsSelector = By.CssSelector("td");

    public IReadOnlyList<StandingTableRow> Read(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var driver = driverFactory.Create();
        driver.Navigate().GoToUrl(options.Value.StandingsUrl);

        var wait = new WebDriverWait(
            driver,
            TimeSpan.FromSeconds(options.Value.WaitTimeoutSeconds));

        var rows = wait.Until(currentDriver =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var candidates = currentDriver.FindElements(TableRowsSelector);
            return candidates.Count >= options.Value.ExpectedTeamCount
                ? candidates
                : null;
        })!;

        return rows
            .Take(options.Value.ExpectedTeamCount)
            .Select(row => new StandingTableRow(
                row.FindElements(CellsSelector)
                    .Select(cell => cell.Text.Trim())
                    .ToArray()))
            .ToArray();
    }
}
