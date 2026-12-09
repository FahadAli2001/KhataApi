public interface IDealerService
{
    Task<List<DealerDto>> GetAllAsync();
    Task<DealerDto?> GetByIdAsync(int id);
    Task<DealerDto> CreateAsync(CreateDealerDto dto);
    Task<bool> UpdateAsync(int id,UpdateDealerDto dto);
    Task<bool> DeleteAsync(int id);
}