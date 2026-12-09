public interface IDealerRepository
{
    Task<List<Dealer>> GetAllAsync();
    Task<Dealer?> GetByIdAsync(int id);
    Task<Dealer> CreateAsync(Dealer dealer);
    Task UpdateAsync(Dealer dealer);
    Task DeleteAsync(Dealer dealer);
}