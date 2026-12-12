public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    public ProductService(IProductRepository repo) => _repo = repo;
    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Unit = dto.Unit
        };

        await _repo.CreateAsync(product);

        return ToDto(product);
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var product = await _repo.GetAllAsync();
        return product.Select(ToDto).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product is null) return null;
        return ToDto(product);

    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _repo.GetByIdAsync(id);
        if (product is null) return false;
        product.Name = dto.Name;
        product.Unit = dto.Unit;
        await _repo.UpdateAsync(product);

        return true;

    }

    private static ProductDto ToDto(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Unit = p.Unit
    };
}