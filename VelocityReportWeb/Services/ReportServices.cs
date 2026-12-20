using Microsoft.Reporting.NETCore;

namespace VelocityReportWeb.Services;

public class ReportServices
{
    private readonly IWebHostEnvironment _env;

    public ReportServices(IWebHostEnvironment env)
    {
        _env = env;
    }

    /// <summary>
    /// Renders an RDLC file from the /Reports folder.
    /// </summary>
    /// <param name="reportFileName">e.g. "RptBankDeposit" (".rdlc" is added if missing)</param>
    /// <param name="dataSets">DatasetName => rows</param>
    /// <param name="parameters">ParameterName => string value</param>
    /// <param name="format">PDF, EXCELOPENXML, WORDOPENXML</param>
    public Task<byte[]> GenerateReport(
        string reportFileName,
        IDictionary<string, IEnumerable<object>> dataSets,
        IDictionary<string, string>? parameters = null,
        string format = "PDF",
        bool enableExternalImages = false)
    {
        if (!reportFileName.EndsWith(".rdlc", StringComparison.OrdinalIgnoreCase))
            reportFileName += ".rdlc";

        var reportPath = Path.Combine(_env.ContentRootPath, "Reports", reportFileName);
        if (!File.Exists(reportPath))
            throw new FileNotFoundException($"Report file not found: {reportPath}");

        using var fs = File.OpenRead(reportPath);
        var report = new LocalReport();
        report.LoadReportDefinition(fs);

        if (enableExternalImages)
            report.EnableExternalImages = true;

        foreach (var ds in dataSets)
            report.DataSources.Add(new ReportDataSource(ds.Key, ds.Value));

        if (parameters != null && parameters.Count > 0)
        {
            var reportParams = parameters.Select(p => new ReportParameter(p.Key, p.Value)).ToArray();
            report.SetParameters(reportParams);
        }

        return Task.FromResult(report.Render(format.ToUpperInvariant()));
    }
}
