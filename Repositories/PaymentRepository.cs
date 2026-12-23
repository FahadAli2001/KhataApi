using Microsoft.EntityFrameworkCore;

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _db;

    public PaymentRepository(AppDbContext db) =>_db=db;

    public async Task<Payment> AddAsync(Payment payment)
    {
        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();
        throw new NotImplementedException();
    }

    public Task<List<Payment>> GetAllAsync()
    {
        return _db.Payments.AsNoTracking().OrderByDescending(p => p.PaymentDate).ToListAsync();
        
    }

    public async Task<Payment?> GetByIdAsync(int id)
    {
        return await _db.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}