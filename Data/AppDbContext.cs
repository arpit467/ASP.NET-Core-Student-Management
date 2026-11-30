using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Models;

namespace StudentManagementApi.Data;

/// <summary>
/// Database context for the Student Management application.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Gets or sets the Students database table.
    /// </summary>
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students");

            entity.HasKey(s => s.Id);

            entity.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(s => s.Email)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(s => s.Course)
                .IsRequired()
                .HasMaxLength(100);

            // Unique constraint on email
            entity.HasIndex(s => s.Email)
                .IsUnique()
                .HasDatabaseName("IX_Students_Email");

            // Performance index for course filtering
            entity.HasIndex(s => s.Course)
                .HasDatabaseName("IX_Students_Course");

            // Index for name searches
            entity.HasIndex(s => s.Name)
                .HasDatabaseName("IX_Students_Name");
        });
    }
}
