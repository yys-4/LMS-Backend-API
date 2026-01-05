using LmsBackend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LmsBackend.Data;

/// <summary>
/// Entity Framework Core Database Context for the LMS application.
/// Inherits from IdentityDbContext to support ASP.NET Core Identity.
/// Provides access to the database and manages entity configurations.
/// </summary>
public class AppDbContext : IdentityDbContext<User>
{
    /// <summary>
    /// Initializes a new instance of the AppDbContext.
    /// </summary>
    /// <param name="options">The options to be used by the DbContext.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Gets or sets the Courses table.
    /// </summary>
    public DbSet<Course> Courses { get; set; }

    /// <summary>
    /// Gets or sets the Modules table.
    /// </summary>
    public DbSet<Module> Modules { get; set; }

    /// <summary>
    /// Gets or sets the Lessons table.
    /// </summary>
    public DbSet<Lesson> Lessons { get; set; }

    /// <summary>
    /// Gets or sets the Enrollments table.
    /// </summary>
    public DbSet<Enrollment> Enrollments { get; set; }

    /// <summary>
    /// Configures the model and relationships using Fluent API.
    /// </summary>
    /// <param name="modelBuilder">The model builder instance.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // IMPORTANT: Call base.OnModelCreating() to configure Identity tables
        base.OnModelCreating(modelBuilder);

        // Configure User entity (custom properties)
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.FullName).HasMaxLength(200);
        });

        // Configure Course entity
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Title).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Description).HasMaxLength(2000);
            entity.Property(c => c.Price).HasColumnType("decimal(18,2)");
            entity.Property(c => c.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
        });

        // Configure Module entity
        modelBuilder.Entity<Module>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Title).IsRequired().HasMaxLength(200);

            // Configure relationship: Course has many Modules
            entity.HasOne(m => m.Course)
                  .WithMany(c => c.Modules)
                  .HasForeignKey(m => m.CourseId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Lesson entity
        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.Title).IsRequired().HasMaxLength(200);
            entity.Property(l => l.Content).HasMaxLength(10000);
            entity.Property(l => l.VideoUrl).HasMaxLength(500);

            // Configure relationship: Module has many Lessons
            entity.HasOne(l => l.Module)
                  .WithMany(m => m.Lessons)
                  .HasForeignKey(l => l.ModuleId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Enrollment entity (Many-to-Many with payload)
        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.Id);

            // Unique constraint to prevent double bookings
            entity.HasIndex(e => new { e.UserId, e.CourseId }).IsUnique();

            entity.Property(e => e.EnrollmentDate).HasDefaultValueSql("GETUTCDATE()");

            // Configure relationship: User has many Enrollments
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Configure relationship: Course has many Enrollments
            entity.HasOne(e => e.Course)
                  .WithMany()
                  .HasForeignKey(e => e.CourseId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
