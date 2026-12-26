using HostelMaintenance.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HostelMaintenance.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MaintenanceRequest>()
            .HasIndex(request => request.RequestCode)
            .IsUnique();
    }
}