using Debts.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Debts.Infrastructure.EF;
public class DebtsDbContext(DbContextOptions<DebtsDbContext> opts) : DbContext(opts)
{
    public DbSet<Debt> Debts => Set<Debt>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Debt>(eb =>
        {
            eb.ToTable("debts");
            eb.HasKey(x => x.DebtId);
            eb.Property(x => x.DebtId).HasColumnName("debt_id").ValueGeneratedOnAdd();
            eb.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
            eb.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
            eb.Property(x => x.Description).HasColumnName("description");
            eb.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18,2).IsRequired();
            eb.Property(x => x.DueDate).HasColumnName("due_date").IsRequired();
            eb.Property(x => x.Status).HasColumnName("status").HasConversion<int>().IsRequired();
            eb.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now() at time zone 'utc'");
            eb.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now() at time zone 'utc'");
            eb.HasIndex(x => new { x.UserId, x.Status });
        });
    }
    public override System.Threading.Tasks.Task<int> SaveChangesAsync(System.Threading.CancellationToken ct = default)
    {
        var now = System.DateTime.UtcNow;
        foreach (var e in ChangeTracker.Entries<Debt>())
        {
            if (e.State == EntityState.Added) { e.Entity.CreatedAt = now; e.Entity.UpdatedAt = now; }
            if (e.State == EntityState.Modified) e.Entity.UpdatedAt = now;
        }
        return base.SaveChangesAsync(ct);
    }
}
