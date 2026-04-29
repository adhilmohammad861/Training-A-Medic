using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Training.A.Medic.Auth.Api.Models;

namespace Training.A.Medic.Auth.Api.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Batch> Batches => Set<Batch>();
    public DbSet<BatchStudent> BatchStudents => Set<BatchStudent>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.TokenHash);
            entity.Property(e => e.TokenHash).HasMaxLength(128);
            entity
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Batch>(entity =>
        {
            entity.ToTable("Batches");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.TrainingCenterId).HasMaxLength(64);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.HasIndex(e => e.TrainingCenterId);
        });

        builder.Entity<BatchStudent>(entity =>
        {
            entity.ToTable("BatchStudents");
            entity.HasKey(e => new { e.BatchId, e.StudentId });
            entity.HasIndex(e => e.StudentId).IsUnique();
            entity
                .HasOne(e => e.Batch)
                .WithMany(b => b.Students)
                .HasForeignKey(e => e.BatchId)
                .OnDelete(DeleteBehavior.Cascade);
            entity
                .HasOne(e => e.Student)
                .WithMany()
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
