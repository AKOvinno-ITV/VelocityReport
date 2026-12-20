namespace VelocityReportWeb.Models;

// Same shape as the API's BankDepositVoucherDto
public class DtoBankDepositVoucher
{
    public string VoucherNo { get; set; } = "";
    public DateTime VoucherDate { get; set; }
    public string ReceivedFrom { get; set; } = "";
    public string ChequeNo { get; set; } = "";
    public DateTime? ChequeDate { get; set; }
    public string ReceivedBank { get; set; } = "";
    public string DepositBank { get; set; } = "";
    public string Project { get; set; } = "";
    public string RefNo { get; set; } = "";
    public string Narration { get; set; } = "";
    public string PreparedBy { get; set; } = "";
    public decimal TotalDr { get; set; }
    public decimal TotalCr { get; set; }
    public string AmountInWords { get; set; } = "";
    public List<DtoVoucherLine> Lines { get; set; } = new();
}

public class DtoVoucherLine
{
    public string AccCode { get; set; } = "";
    public string AccDescription { get; set; } = "";
    public string ResCode { get; set; } = "";
    public string ResDescription { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal? Qty { get; set; }
    public decimal? Rate { get; set; }
    public decimal DrAmount { get; set; }
    public decimal CrAmount { get; set; }
}
