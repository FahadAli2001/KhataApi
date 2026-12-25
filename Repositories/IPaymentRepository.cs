public interface IPaymentRepository
{
    public Task<List<Payment>> GetAllAsync();
    public Task<Payment?> GetByIdAsync(int id);
    public Task<Payment> AddAsync(Payment payment);
    public Task<decimal> GetTotalForDealerAsync(int dealerId, DateTime? asOf = null);

}