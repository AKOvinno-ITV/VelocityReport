using VelocityReport.Application.Common;
using VelocityReport.Application.DTOs;
using VelocityReport.Application.Interfaces;

namespace VelocityReport.Application.Services;

public class BankDepositService : IBankDepositService
{
    private readonly IBankDepositRepository _repository;

    public BankDepositService(IBankDepositRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApiResponse<BankDepositVoucherDto>> GetAsync(string comcod, string voucherNo)
    {
        if (string.IsNullOrWhiteSpace(voucherNo))
            return ApiResponse<BankDepositVoucherDto>.FailureResponse("Voucher number is required.");

        var voucher = await _repository.GetByVoucherNoAsync(comcod, voucherNo.Trim());
        if (voucher is null)
            return ApiResponse<BankDepositVoucherDto>.FailureResponse("Voucher not found.");

        var totalDr = voucher.Lines.Sum(l => l.DrAmount);
        var totalCr = voucher.Lines.Sum(l => l.CrAmount);

        var dto = new BankDepositVoucherDto
        {
            VoucherNo = voucher.VoucherNo,
            VoucherDate = voucher.VoucherDate,
            ReceivedFrom = voucher.ReceivedFrom,
            ChequeNo = voucher.ChequeNo,
            ChequeDate = voucher.ChequeDate,
            ReceivedBank = voucher.ReceivedBank,
            DepositBank = voucher.DepositBank,
            Project = voucher.Project,
            RefNo = voucher.RefNo,
            Narration = voucher.Narration,
            PreparedBy = voucher.PreparedBy,
            TotalDr = totalDr,
            TotalCr = totalCr,
            AmountInWords = NumberToWords.ToTakaWords(totalDr),
            Lines = voucher.Lines.Select(l => new VoucherLineDto
            {
                AccCode = l.AccCode,
                AccDescription = l.AccDescription,
                ResCode = l.ResCode,
                ResDescription = l.ResDescription,
                Unit = l.Unit,
                Qty = l.Qty,
                Rate = l.Rate,
                DrAmount = l.DrAmount,
                CrAmount = l.CrAmount
            }).ToList()
        };

        return ApiResponse<BankDepositVoucherDto>.SuccessResponse(dto);
    }
}
