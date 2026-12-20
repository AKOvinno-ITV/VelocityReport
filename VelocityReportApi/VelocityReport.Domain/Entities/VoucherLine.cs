namespace VelocityReport.Domain.Entities;

public class VoucherLine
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
