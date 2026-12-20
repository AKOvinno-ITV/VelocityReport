using VelocityReport.Application.Interfaces;
using VelocityReport.Domain.Entities;

namespace VelocityReport.Infrastructure.Repositories;

// Demo data only. No database.
public class InMemoryBankDepositRepository : IBankDepositRepository
{
    private readonly List<BankDepositVoucher> _vouchers = BuildSeedData();

    public Task<BankDepositVoucher?> GetByVoucherNoAsync(string comcod, string voucherNo)
    {
        var voucher = _vouchers.FirstOrDefault(v =>
            v.ComCod == comcod &&
            string.Equals(v.VoucherNo, voucherNo, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(voucher);
    }

    private static List<BankDepositVoucher> BuildSeedData()
    {
        // 1) The voucher from the sample PDF
        var v1 = new BankDepositVoucher
        {
            ComCod = "001",
            VoucherNo = "BC202612000001",
            VoucherDate = new DateTime(2026, 12, 1),
            ReceivedFrom = "01F APRT. E-1",
            ChequeNo = "sfsfsfs",
            ChequeDate = new DateTime(2026, 10, 5),
            ReceivedBank = ",Agrani Bank,City Bank PLC",
            DepositBank = "Standard Bank Ltd CD A/C-4142",
            Project = "iTV Prime",
            RefNo = "",
            Narration = "Collection Confirmation",
            PreparedBy = "iTech Velocity",
            Lines = new List<VoucherLine>
            {
                new()
                {
                    AccCode = "180010010001", AccDescription = "AR - iTV Prime",
                    ResCode = "500100110005", ResDescription = "01F APRT. E-1 {Rezaul Karim}",
                    Unit = "SFT", CrAmount = 10000m
                },
                new()
                {
                    AccCode = "190020010007", AccDescription = "Standard Bank Ltd CD A/C-4142",
                    DrAmount = 10000m
                }
            }
        };

        // 2) Three credit lines, total has paisa (tests amount in words)
        var v2 = new BankDepositVoucher
        {
            ComCod = "001",
            VoucherNo = "BC202612000002",
            VoucherDate = new DateTime(2026, 12, 3),
            ReceivedFrom = "02B APRT. C-3",
            ChequeNo = "CHQ-778201",
            ChequeDate = new DateTime(2026, 12, 2),
            ReceivedBank = "Dutch-Bangla Bank PLC",
            DepositBank = "Standard Bank Ltd CD A/C-4142",
            Project = "iTV Prime",
            RefNo = "REF-2026-045",
            Narration = "Installment collection for December",
            PreparedBy = "iTech Velocity",
            Lines = new List<VoucherLine>
            {
                new() { AccCode = "180010010001", AccDescription = "AR - iTV Prime", ResCode = "500100110011", ResDescription = "02B APRT. C-3 {Anika Rahman}", Unit = "SFT", CrAmount = 25000m },
                new() { AccCode = "180010010001", AccDescription = "AR - iTV Prime", ResCode = "500100110012", ResDescription = "02B APRT. C-3 {Anika Rahman} (parking)", Unit = "SFT", CrAmount = 30000.50m },
                new() { AccCode = "180010010001", AccDescription = "AR - iTV Prime", ResCode = "500100110013", ResDescription = "02B APRT. C-3 {Anika Rahman} (utility)", Unit = "SFT", CrAmount = 20000m },
                new() { AccCode = "190020010007", AccDescription = "Standard Bank Ltd CD A/C-4142", DrAmount = 75000.50m }
            }
        };

        // 3) Many lines, tests multi-page output
        var v3Lines = new List<VoucherLine>();
        for (var i = 1; i <= 40; i++)
        {
            v3Lines.Add(new VoucherLine
            {
                AccCode = "180010010001",
                AccDescription = "AR - iTV Prime",
                ResCode = $"5001001100{i:00}",
                ResDescription = $"Unit {i:00} installment {{Customer {i:00}}}",
                Unit = "SFT",
                CrAmount = 1500m
            });
        }
        v3Lines.Add(new VoucherLine { AccCode = "190020010007", AccDescription = "Standard Bank Ltd CD A/C-4142", DrAmount = 60000m });

        var v3 = new BankDepositVoucher
        {
            ComCod = "001",
            VoucherNo = "BC202612000003",
            VoucherDate = new DateTime(2026, 12, 5),
            ReceivedFrom = "Multiple customers",
            ChequeNo = "BULK-001",
            ChequeDate = new DateTime(2026, 12, 4),
            ReceivedBank = "Various banks",
            DepositBank = "Standard Bank Ltd CD A/C-4142",
            Project = "iTV Prime",
            RefNo = "BULK",
            Narration = "Bulk deposit (long voucher to test page breaks)",
            PreparedBy = "iTech Velocity",
            Lines = v3Lines
        };

        return new List<BankDepositVoucher> { v1, v2, v3 };
    }
}
