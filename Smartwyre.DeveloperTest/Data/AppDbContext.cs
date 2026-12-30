using Microsoft.EntityFrameworkCore;
using Smartwyre.DeveloperTest.Types;
using System;

namespace Smartwyre.DeveloperTest.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Rebate> Rebates => Set<Rebate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Rebate>(entity =>
        {
            entity.ToTable("rebates");
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Id).HasColumnName("id");
            entity.Property(i => i.Identifier).HasColumnName("rebate_identifier");
            entity.Property(i => i.IncentiveType).HasColumnName("incentive_type").HasConversion<string>();
            entity.Property(i => i.Amount).HasColumnName("amount");
            entity.Property(i => i.Percentage).HasColumnName("percentage");
        });
    }
}
