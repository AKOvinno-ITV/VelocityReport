namespace VelocityReportWeb.Models;

// One printed row of the voucher table (DataSet1 in RptBankDeposit.rdlc).
// RowType "M" = main row (account), "D" = detail row (resource, printed small below the main row).
// Everything is a string so the RDLC only has to display it.
public class VoucherReportRow
{
    public string RowType { get; set; } = "M";
    public string Code { get; set; } = "";
    public string Description { get; set; } = "";
    public string Unit { get; set; } = "";
    public string Qty { get; set; } = "";
    public string Rate { get; set; } = "";
    public string DrAmount { get; set; } = "";
    public string CrAmount { get; set; } = "";
}
