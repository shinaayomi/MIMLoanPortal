using Microsoft.EntityFrameworkCore;
using LoanApplicationPortal.Models;

namespace LoanApplicationPortal.Data
{
  public class ApplicationDbContext : DbContext
  {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<LoanApplication> LoanApplications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<LoanApplication>()
          .Property(a => a.LoanAmount)
          .HasColumnType("decimal(18,2)");

      base.OnModelCreating(modelBuilder);
    }
  }
}