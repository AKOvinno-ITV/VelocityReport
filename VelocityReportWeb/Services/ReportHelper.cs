using Microsoft.AspNetCore.Mvc;

namespace VelocityReportWeb.Services;

public static class ReportHelper
{
    private static readonly Dictionary<string, string> ContentTypes = new()
    {
        ["PDF"] = "application/pdf",
        ["EXCELOPENXML"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        ["WORDOPENXML"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        ["CSV"] = "text/csv"
    };

    private static readonly Dictionary<string, string> Extensions = new()
    {
        ["PDF"] = "pdf",
        ["EXCELOPENXML"] = "xlsx",
        ["WORDOPENXML"] = "docx",
        ["CSV"] = "csv"
    };

    public static IActionResult GetFileResult(byte[] bytes, string format, string fileName,
        bool inline = false, HttpResponse? response = null)
    {
        format = format.ToUpperInvariant();

        var contentType = ContentTypes.ContainsKey(format) ? ContentTypes[format] : "application/octet-stream";
        var ext = Extensions.ContainsKey(format) ? Extensions[format] : "bin";
        var fullFileName = $"{fileName}_{DateTime.Now:yyyyMMddHHmmss}.{ext}";

        // Preview: open the PDF inside the browser tab
        if (inline && format == "PDF" && response != null)
        {
            response.Headers.Append("Content-Disposition", $"inline; filename={fullFileName}");
            return new FileContentResult(bytes, contentType);
        }

        // Otherwise: force download
        return new FileContentResult(bytes, contentType)
        {
            FileDownloadName = fullFileName
        };
    }
}
