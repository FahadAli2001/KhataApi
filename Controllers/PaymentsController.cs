using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace KhataApi.Controllers;

[ApiController]
[Route("api/payment")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;
    public PaymentsController(IPaymentService service) => _service = service;
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var payment = await _service.GetAllAsync();

        return Ok(payment);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var payment = await _service.GetByIdAsync(id);
        if (payment is null)
        {
            return NotFound("No payment found");
        }

        return Ok(payment);
    }

    [HttpPost]
    public async Task<IActionResult>Create(CreatePaymentDto dto)
    {
        var result = await _service.CreateAsync(dto);
        switch (result.Status)
        {
            case PaymentCreateStatus.DealerNotFound:
                return NotFound($"Dealer {dto.DealerId} not found.");
            default:
                return CreatedAtAction(nameof(GetById),new{id=result.Payment!.Id},result.Payment);
        }
    }
}
