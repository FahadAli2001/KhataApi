using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/bills")]

public class BillsController : ControllerBase
{
    private readonly IBillService _billService;
    public BillsController(IBillService billService) => _billService = billService;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var bills = await _billService.GetAllAsync();
        return Ok(bills);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var bills = await _billService.GetByIdAsync(id);
        if (bills is null)
        {
            return NotFound($"Bill {id} not found.");
        }
        return Ok(bills);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePost(CreateBillDto dto)
    {
        var result = await _billService.CreateAsync(dto);

        switch (result.Status)
        {
            case BillCreateStatus.DealerNotFound:
                return NotFound($"Dealer {dto.DealerId} not found.");

            case BillCreateStatus.ProductNotFound:
                return NotFound("One or more products not found.");

            case BillCreateStatus.LineTotalMismatch:
                return BadRequest("LineTotal must equal Quantity x UnitPrice.");


            default:
                return CreatedAtAction(nameof(GetById), new { id = result.Bill!.Id }, result.Bill);

        }
    }

}