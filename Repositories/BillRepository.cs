using Microsoft.EntityFrameworkCore;

public class BillRepository : IBillRepository
{
    private readonly AppDbContext _db;
    public BillRepository(AppDbContext db) => _db = db;

    
    public async Task<Bill> CreateAsync(Bill bill)
    {
        _db.Bills.Add(bill);
        await _db.SaveChangesAsync();
        return bill;
      
    }

    public async Task<List<Bill>> GetAllAsync()
    {
        return await _db.Bills.AsTracking().Include(b => b.BillItems).ThenInclude(i => i.Product).ToListAsync();
    }

    public Task<Bill?> GetByIdAsync(int id)
    {
        return _db.Bills
            .Include(b => b.BillItems)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<decimal> GetTotalForDealerAsync(int dealerId, DateTime? asOf = null)
{
    var query = _db.Bills.Where(b => b.DealerId == dealerId);

    if (asOf.HasValue)
        query = query.Where(b => b.BillDate <= asOf.Value);

    return await query.SumAsync(b => (decimal?)b.TotalAmount) ?? 0;
}
}