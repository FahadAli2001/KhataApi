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

    public async Task<Bill?> GetByIdAsync(int id)
    {
        return await _db.Bills
            .Include(b => b.BillItems)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(b => b.Id == id);
    }
}