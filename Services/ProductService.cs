public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    public ProductService(IProductRepository repo) => _repo = repo;
    public Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        throw new NotImplementedException();
    }

    public Task<List<ProductDto>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<ProductDto?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        throw new NotImplementedException();
    }
}