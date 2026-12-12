using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/product")]

public class ProductController : ControllerBase
{
    private readonly IProductService _service;
    public ProductController(IProductService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var product = await _service.GetAllAsync();
        return Ok(product);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound(new { error = "Not Found" });
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateProductDto dto)
    {
        var product = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById),new {id=product.Id},product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id , UpdateProductDto dto)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound(new { error = $"{product} NOT FOUND" });
        }

        return NoContent();

    }
}