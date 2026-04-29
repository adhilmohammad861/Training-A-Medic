using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using training.a.medic.exam.api.src.models;

namespace training.a.medic.exam.api.src.config.database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Kpi> Kpis => Set<Kpi>();
    public DbSet<TrainingCenter> TrainingCenters => Set<TrainingCenter>();
    public DbSet<Test> Tests => Set<Test>();
    public DbSet<TestQuestion> TestQuestions => Set<TestQuestion>();
    public DbSet<Assignment> Assignments => Set<Assignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // InMemory provider cannot natively store JsonDocument — use a string converter for it.
        // Npgsql uses its built-in jsonb mapping (no converter needed).
        bool isInMemory = Database.ProviderName?.Contains("InMemory") == true;

        var jsonConverter = new ValueConverter<JsonDocument?, string?>(
            v => v == null ? null : v.RootElement.GetRawText(),
            v => v == null ? null : JsonDocument.Parse(v));

        modelBuilder.Entity<Kpi>(entity =>
        {
            entity.ToTable("kpis");
            entity.HasKey(k => k.Id);
            entity.Property(k => k.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(k => k.Name).IsRequired().HasMaxLength(255);
            entity.Property(k => k.CreatedAt).HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<TrainingCenter>(entity =>
        {
            entity.ToTable("training_centers");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(t => t.Name).IsRequired().HasMaxLength(255);
            entity.Property(t => t.CreatedAt).HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.ToTable("questions");
            entity.HasKey(q => q.Id);
            entity.Property(q => q.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(q => q.Content).IsRequired().HasColumnType("text");
            entity.Property(q => q.Difficulty).IsRequired().HasMaxLength(50);
            entity.Property(q => q.Status).IsRequired().HasMaxLength(50).HasDefaultValue("draft");
            entity.Property(q => q.CreatedAt).HasDefaultValueSql("NOW()");
            entity.Property(q => q.UpdatedAt).HasDefaultValueSql("NOW()");

            if (isInMemory)
            {
                // String converter so InMemory can store the JSON payload
                entity.Property(q => q.AnswerOptions).HasConversion(jsonConverter);
                entity.Property(q => q.ScoreCriteria).HasConversion(jsonConverter);
            }
            else
            {
                // Npgsql maps JsonDocument natively to jsonb
                entity.Property(q => q.AnswerOptions).HasColumnType("jsonb");
                entity.Property(q => q.ScoreCriteria).HasColumnType("jsonb");
            }

            entity.HasOne(q => q.Kpi)
                  .WithMany(k => k.Questions)
                  .HasForeignKey(q => q.KpiId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(q => q.TrainingCenter)
                  .WithMany(t => t.Questions)
                  .HasForeignKey(q => q.TrainingCenterId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(q => q.Status).HasDatabaseName("idx_questions_status");
            entity.HasIndex(q => q.KpiId).HasDatabaseName("idx_questions_kpi_id");
            entity.HasIndex(q => q.Difficulty).HasDatabaseName("idx_questions_difficulty");
        });

        modelBuilder.Entity<Test>(entity =>
        {
            entity.ToTable("tests");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(t => t.Title).IsRequired().HasMaxLength(500);
            entity.Property(t => t.Description).HasMaxLength(2000);
            entity.Property(t => t.Status).IsRequired().HasMaxLength(50).HasDefaultValue("draft");
            entity.Property(t => t.CreatedAt).HasDefaultValueSql("NOW()");
            entity.Property(t => t.UpdatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(t => t.TrainingCenter)
                  .WithMany()
                  .HasForeignKey(t => t.TrainingCenterId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(t => t.Status).HasDatabaseName("idx_tests_status");
            entity.HasIndex(t => t.TrainingCenterId).HasDatabaseName("idx_tests_training_center_id");
        });

        modelBuilder.Entity<TestQuestion>(entity =>
        {
            entity.ToTable("test_questions");
            entity.HasKey(tq => tq.Id);
            entity.Property(tq => tq.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(tq => tq.TimerSeconds).HasDefaultValue(120);

            entity.HasOne(tq => tq.Test)
                  .WithMany(t => t.TestQuestions)
                  .HasForeignKey(tq => tq.TestId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(tq => tq.Question)
                  .WithMany()
                  .HasForeignKey(tq => tq.QuestionId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(tq => new { tq.TestId, tq.Order }).HasDatabaseName("idx_test_questions_test_order");
        });

        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.ToTable("assignments");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(a => a.StudentId).IsRequired().HasMaxLength(255);
            entity.Property(a => a.Status).IsRequired().HasMaxLength(50).HasDefaultValue("pending");
            entity.Property(a => a.AssignedDate).HasDefaultValueSql("NOW()");

            entity.HasOne(a => a.Test)
                  .WithMany()
                  .HasForeignKey(a => a.TestId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(a => a.StudentId).HasDatabaseName("idx_assignments_student_id");
            entity.HasIndex(a => a.Status).HasDatabaseName("idx_assignments_status");
            entity.HasIndex(a => a.Deadline).HasDatabaseName("idx_assignments_deadline");
        });
    }
}

