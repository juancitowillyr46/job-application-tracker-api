using JobTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) 
        : base(options)
    {
    }   

    public DbSet<JobApplication> JobApplications => Set<JobApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.VacancyTitle)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.CompanyName)
                .HasMaxLength(150);
            
            entity.Property(x => x.SalaryMin)
                .HasColumnType("decimal(18,2)");

            entity.Property(x => x.SalaryMax)
                .HasColumnType("decimal(18,2)");
        });
    }
}