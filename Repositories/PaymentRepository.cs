using Microsoft.EntityFrameworkCore;

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _db;

    public PaymentRepository(AppDbContext db) => _db = db;

    public async Task<Payment> AddAsync(Payment payment)
    {
        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();
        return payment;
    }

    public Task<List<Payment>> GetAllAsync()
    {
        return _db.Payments.AsNoTracking().OrderByDescending(p => p.PaymentDate).ToListAsync();

    }

    public Task<Payment?> GetByIdAsync(int id)
    {
        return _db.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}