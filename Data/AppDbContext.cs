using Microsoft.EntityFrameworkCore;

public class AppDbContext   : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options){}

    public DbSet<Dealer> Dealers => Set<Dealer>();
    public DbSet<DealerPaymentAccount> DealerPaymentAccounts => Set<DealerPaymentAccount>();
    public DbSet<Product> Products => Set<Product>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DealerPaymentAccount>()
            .HasOne(a => a.Dealer)
            .WithMany(d => d.PaymentAccounts)
            .HasForeignKey(a => a.DealerId);
    }
}