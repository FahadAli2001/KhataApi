using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/dealers/{dealerId}/balance")]
public class BalanceController : ControllerBase
{
    private readonly IBalanceService _service;

    public BalanceController(IBalanceService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetBalance(int dealerId, [FromQuery] DateTime? asOf)
    {
        var balance = await _service.GetDealerBalanceAsync(dealerId, asOf);

        if (balance is null)
            return NotFound($"Dealer {dealerId} not found.");

        return Ok(balance);
    }
}