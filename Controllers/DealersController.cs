using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/dealer")]

public class DealerController : ControllerBase
{
    private readonly IDealerService _service;
    public DealerController(IDealerService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var dealer =await _service.GetByIdAsync(id);
        if (dealer is null)
        {
            return NotFound($"Dealer with id : {id} not found");
        }

        return Ok(dealer);
    }

    [HttpPost]
    public async Task<IActionResult> CreateDealer(CreateDealerDto dto)
    {
        var dealer = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById),new {id = dealer.Id},dealer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDealer(int id,UpdateDealerDto dto)
    {
        var updated = await _service.UpdateAsync(id,dto);
        if (!updated)
        {
            return NotFound($"Dealer {id} not found.");
        }

        return NoContent();
    }
}