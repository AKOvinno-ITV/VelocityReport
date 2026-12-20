using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VelocityReportWeb.Models;
using VelocityReportWeb.Services;

namespace VelocityReportWeb.Pages;

public class BankDepositModel : PageModel
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private readonly ApiClientService _api;
    private readonly ReportServices _reportService;
    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;

    public BankDepositModel(ApiClientService api, ReportServices reportService,
        IConfiguration config, IWebHostEnvironment env)
    {
        _api = api;
        _reportService = reportService;
        _config = config;
        _env = env;
    }

    public string DefaultVoucherNo => _config["Demo:DefaultVoucherNo"] ?? "";

    public void OnGet()
    {
    }

    // Called by the browser: /bank-deposit?handler=Voucher&voucherNo=...
    public async Task<IActionResult> OnGetVoucher(string? voucherNo)
    {
        var result = await LoadVoucherAsync(voucherNo);
        return new JsonResult(result);
    }

    // Called by the export form: POST /bank-deposit?handler=Download
    public async Task<IActionResult> OnPostDownload(string voucherNo, string format = "PDF")
    {
        var result = await LoadVoucherAsync(voucherNo);
        if (!result.Success || result.Data == null)
            return NotFound(result.Message);

        var v = result.Data;
        var comcod = _config["Demo:Comcod"] ?? "";
        var userName = _config["Demo:UserName"] ?? "";

        // Logo: the report reads it as a file:// address
        var logoRelative = (_config["Company:Logo"] ?? "").TrimStart('/');
        var logoPath = Path.Combine(_env.WebRootPath, logoRelative);
        var logoUri = System.IO.File.Exists(logoPath) ? new Uri(logoPath).AbsoluteUri : "";

        var printSource = $"{HttpContext.Connection.RemoteIpAddress}, {userName},{comcod}, " +
                          $"{DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt", Inv)}";

        var parameters = new Dictionary<string, string>
        {
            { "companyName", _config["Company:Name"] ?? "" },
            { "companyAddress", _config["Company:Address"] ?? "" },
            { "companyLogo", logoUri },
            { "systemSign", _config["Company:SystemSign"] ?? "" },
            { "reportTitle", "Bank Deposit" },
            { "voucherNo", v.VoucherNo },
            { "voucherDate", v.VoucherDate.ToString("dd-MMM-yyyy", Inv) },
            { "receivedFrom", v.ReceivedFrom },
            { "chequeNo", v.ChequeNo },
            { "chequeDate", v.ChequeDate?.ToString("dd-MMM-yyyy", Inv) ?? "" },
            { "receivedBank", v.ReceivedBank },
            { "depositBank", v.DepositBank },
            { "project", v.Project },
            { "refNo", v.RefNo },
            { "amountInWords", v.AmountInWords },
            { "narration", v.Narration },
            { "totalDr", Money(v.TotalDr) },
            { "totalCr", Money(v.TotalCr) },
            { "preparedBy", v.PreparedBy },
            { "printSource", printSource }
        };

        var dataSets = new Dictionary<string, IEnumerable<object>>
        {
            { "DataSet1", BuildRows(v) }
        };

        var inline = false;
        if (format == "Preview")
        {
            format = "PDF";
            inline = true;
        }

        try
        {
            var bytes = await _reportService.GenerateReport(
                reportFileName: "RptBankDeposit",
                dataSets: dataSets,
                parameters: parameters,
                format: format,
                enableExternalImages: true);

            return ReportHelper.GetFileResult(bytes, format, "BankDeposit_" + v.VoucherNo,
                inline: inline, response: Response);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return BadRequest($"Error processing request: {ex.Message}");
        }
    }

    private Task<ApiResponse<DtoBankDepositVoucher>> LoadVoucherAsync(string? voucherNo)
    {
        var comcod = _config["Demo:Comcod"] ?? "";
        return _api.GetAsync<DtoBankDepositVoucher>(
            $"Accounts/get-bank-deposit?comcod={Uri.EscapeDataString(comcod)}" +
            $"&voucherno={Uri.EscapeDataString(voucherNo ?? "")}");
    }

    // Each voucher line becomes a main row; a resource, if present, becomes a small second row.
    private static List<VoucherReportRow> BuildRows(DtoBankDepositVoucher v)
    {
        var rows = new List<VoucherReportRow>();

        foreach (var l in v.Lines)
        {
            rows.Add(new VoucherReportRow
            {
                RowType = "M",
                Code = l.AccCode,
                Description = l.AccDescription,
                Unit = l.Unit,
                Qty = Money(l.Qty),
                Rate = Money(l.Rate),
                DrAmount = Money(l.DrAmount),
                CrAmount = Money(l.CrAmount)
            });

            if (!string.IsNullOrWhiteSpace(l.ResCode) || !string.IsNullOrWhiteSpace(l.ResDescription))
            {
                rows.Add(new VoucherReportRow
                {
                    RowType = "D",
                    Code = l.ResCode,
                    Description = l.ResDescription
                });
            }
        }

        return rows;
    }

    // Zero or null prints as blank, like the original voucher
    private static string Money(decimal? value)
        => value is null or 0 ? "" : value.Value.ToString("#,##0.00", Inv);
}
