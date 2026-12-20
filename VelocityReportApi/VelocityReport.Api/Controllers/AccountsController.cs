using Microsoft.AspNetCore.Mvc;
using VelocityReport.Application.Common;
using VelocityReport.Application.DTOs;
using VelocityReport.Application.Services;

namespace VelocityReport.Api.Controllers;

[ApiController]
[Route("Accounts")]
public class AccountsController : ControllerBase
{
    private readonly IBankDepositService _service;

    public AccountsController(IBankDepositService service)
    {
        _service = service;
    }

    // GET /Accounts/get-bank-deposit?comcod=001&voucherno=BC202612000001
    [HttpGet("get-bank-deposit")]
    public async Task<ActionResult<ApiResponse<BankDepositVoucherDto>>> GetBankDeposit(
        [FromQuery] string comcod = "", [FromQuery] string voucherno = "")
    {
        var result = await _service.GetAsync(comcod, voucherno);
        return Ok(result);
    }
}
