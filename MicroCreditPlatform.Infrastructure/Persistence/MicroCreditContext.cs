using MicroCreditPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MicroCreditPlatform.Infrastructure.Persistence;

public class MicroCreditContext : DbContext
{
    public MicroCreditContext(DbContextOptions<MicroCreditContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<CreditApplication> CreditApplications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Nif).IsUnique();
            entity.Property(e => e.Nif).IsRequired().HasMaxLength(9);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(15);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(200);
            entity.Property(e => e.MonthlyIncome).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.CreditLimit).HasPrecision(18, 2);
        });

        modelBuilder.Entity<CreditApplication>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RequestedAmount).IsRequired().HasPrecision(18, 2);
            entity.Property(e => e.TermInMonths).IsRequired();
            entity.Property(e => e.RiskScore).HasPrecision(5, 2);
            entity.Property(e => e.InterestRate).HasPrecision(5, 2);
            entity.Property(e => e.MonthlyPayment).HasPrecision(18, 2);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.Property(e => e.DecisionReason).HasMaxLength(500);
            entity.HasOne(e => e.User)
                  .WithMany(u => u.CreditApplications)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });


    }
}
