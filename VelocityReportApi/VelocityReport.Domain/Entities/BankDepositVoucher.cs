namespace VelocityReport.Domain.Entities;

public class BankDepositVoucher
{
    public string ComCod { get; set; } = "";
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
    public List<VoucherLine> Lines { get; set; } = new();
}
