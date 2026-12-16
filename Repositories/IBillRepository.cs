public interface IBillRepository
{
    Task<List<Bill>> GetAllAsync();
    Task<Bill?> GetByIdAsync(int id);
    Task<Bill> CreateAsync(Bill bill);
}