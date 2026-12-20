using VelocityReport.Domain.Entities;

namespace VelocityReport.Application.Interfaces;

public interface IBankDepositRepository
{
    Task<BankDepositVoucher?> GetByVoucherNoAsync(string comcod, string voucherNo);
}
