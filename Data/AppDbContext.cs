using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Dealer> Dealers => Set<Dealer>();
    public DbSet<DealerPaymentAccount> DealerPaymentAccounts => Set<DealerPaymentAccount>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Bill> Bills => Set<Bill>();
    public DbSet<BillItem> BillItems => Set<BillItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DealerPaymentAccount>()
            .HasOne(a => a.Dealer)
            .WithMany(d => d.PaymentAccounts)
            .HasForeignKey(a => a.DealerId);

        modelBuilder.Entity<Bill>()
    .Property(b => b.TotalAmount)
    .HasPrecision(18, 2);

        modelBuilder.Entity<BillItem>()
            .Property(i => i.Quantity)
            .HasPrecision(18, 3);//decimal k baad 3 digits

        modelBuilder.Entity<BillItem>()
            .Property(i => i.UnitPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<BillItem>()
            .Property(i => i.LineTotal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);
    }
}