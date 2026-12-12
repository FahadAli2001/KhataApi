using Microsoft.EntityFrameworkCore;

public class DealerRepository : IDealerRepository
{
    private readonly AppDbContext _db;
    public DealerRepository(AppDbContext db) => _db = db;

    public async Task<Dealer> CreateAsync(Dealer dealer)
    {
        _db.Dealers.Add(dealer);
        await _db.SaveChangesAsync();
        return dealer; 
    }

    public async Task DeleteAsync(Dealer dealer)
    {
        _db.Dealers.Remove(dealer);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Dealer>> GetAllAsync()
    {
        return await _db.Dealers.AsNoTracking().ToListAsync();
    }

    public async Task<Dealer?> GetByIdAsync(int id)
    {
      return await _db.Dealers.FindAsync(id) ;
      
    }

    public async Task UpdateAsync(Dealer dealer)
    {
        _db.Dealers.Update(dealer);
        await _db.SaveChangesAsync();
    }
}