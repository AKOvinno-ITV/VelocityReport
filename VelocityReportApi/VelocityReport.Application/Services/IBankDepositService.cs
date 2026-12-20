using VelocityReport.Application.Common;
using VelocityReport.Application.DTOs;

namespace VelocityReport.Application.Services;

public interface IBankDepositService
{
    Task<ApiResponse<BankDepositVoucherDto>> GetAsync(string comcod, string voucherNo);
}
