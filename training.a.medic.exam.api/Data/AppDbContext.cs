using TrainingAMedic.Exam.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace TrainingAMedic.Exam.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Test> Tests => Set<Test>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<TestQuestion> TestQuestions => Set<TestQuestion>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Batch> Batches => Set<Batch>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<Answer> Answers => Set<Answer>();
    public DbSet<Violation> Violations => Set<Violation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Test config
        modelBuilder.Entity<Test>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Status)
             .HasConversion<string>()
             .HasDefaultValue(TestStatus.Draft);
            e.Property(t => t.Title).IsRequired().HasMaxLength(200);
            e.Property(t => t.Description).HasMaxLength(1000);
        });

        // Question config
        modelBuilder.Entity<Question>(e =>
        {
            e.HasKey(q => q.Id);
            e.Property(q => q.Text).IsRequired().HasMaxLength(1000);
            e.Property(q => q.Topic).HasMaxLength(200);
            e.Property(q => q.TimerSeconds).HasDefaultValue(120);
        });

        // TestQuestion junction
        modelBuilder.Entity<TestQuestion>(e =>
        {
            e.HasKey(tq => tq.Id);
            e.HasIndex(tq => new { tq.TestId, tq.QuestionId }).IsUnique();
            e.HasOne(tq => tq.Test)
             .WithMany(t => t.TestQuestions)
             .HasForeignKey(tq => tq.TestId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(tq => tq.Question)
             .WithMany(q => q.TestQuestions)
             .HasForeignKey(tq => tq.QuestionId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Assignment config
        modelBuilder.Entity<Assignment>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Status).HasConversion<string>().HasDefaultValue(AssignmentStatus.Active);
            // A student cannot be assigned the same test twice
            e.HasIndex(a => new { a.TestId, a.StudentId })
             .IsUnique()
             .HasFilter($"\"{nameof(Assignment.StudentId)}\" IS NOT NULL");
            e.HasOne(a => a.Test).WithMany().HasForeignKey(a => a.TestId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(a => a.Student).WithMany(s => s.Assignments).HasForeignKey(a => a.StudentId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(a => a.Batch).WithMany(b => b.Assignments).HasForeignKey(a => a.BatchId).OnDelete(DeleteBehavior.SetNull);
        });

        // Answer config
        modelBuilder.Entity<Answer>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.SelectedOption).IsRequired().HasMaxLength(1);
            e.HasOne(a => a.Assignment).WithMany(a => a.Answers).HasForeignKey(a => a.AssignmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(a => a.Question).WithMany().HasForeignKey(a => a.QuestionId).OnDelete(DeleteBehavior.Restrict);
        });

        // Violation config
        modelBuilder.Entity<Violation>(e =>
        {
            e.HasKey(v => v.Id);
            e.Property(v => v.Type).IsRequired().HasMaxLength(50);
            e.HasOne(v => v.Assignment).WithMany(a => a.Violations).HasForeignKey(v => v.AssignmentId).OnDelete(DeleteBehavior.Cascade);
        });

        // Student config
        modelBuilder.Entity<Student>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Name).IsRequired().HasMaxLength(200);
            e.Property(s => s.Email).IsRequired().HasMaxLength(200);
        });

        // Batch config
        modelBuilder.Entity<Batch>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.Name).IsRequired().HasMaxLength(200);
        });

        // Seed mock questions (simulates EXAM-001 question bank — swap with real data later)
        SeedMockQuestions(modelBuilder);
        // Seed mock students + batches (simulates AUTH-003 / AUTH-007 — swap with real data later)
        SeedMockStudentsAndBatches(modelBuilder);
    }

    private static void SeedMockQuestions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Question>().HasData(
            // Cardiology
            new Question
            {
                Id = new Guid("11111111-0000-0000-0000-000000000001"),
                Text = "A 55-year-old male presents with crushing chest pain radiating to the left arm, diaphoresis, and nausea. ECG shows ST-elevation in leads II, III, and aVF. Which artery is most likely occluded?",
                Topic = "Cardiology",
                OptionA = "Left anterior descending artery",
                OptionB = "Right coronary artery",
                OptionC = "Left circumflex artery",
                OptionD = "Left main coronary artery",
                CorrectAnswer = "B", TimerSeconds = 120
            },
            new Question
            {
                Id = new Guid("11111111-0000-0000-0000-000000000002"),
                Text = "Which of the following is the first-line treatment for stable angina pectoris?",
                Topic = "Cardiology",
                OptionA = "Aspirin and nitrates",
                OptionB = "Beta-blockers and long-acting nitrates",
                OptionC = "Calcium channel blockers only",
                OptionD = "ACE inhibitors and diuretics",
                CorrectAnswer = "B", TimerSeconds = 120
            },
            // Pharmacology
            new Question
            {
                Id = new Guid("11111111-0000-0000-0000-000000000003"),
                Text = "A patient is prescribed warfarin for atrial fibrillation. Which vitamin does warfarin antagonize to exert its anticoagulant effect?",
                Topic = "Pharmacology",
                OptionA = "Vitamin C",
                OptionB = "Vitamin D",
                OptionC = "Vitamin K",
                OptionD = "Vitamin B12",
                CorrectAnswer = "C", TimerSeconds = 120
            },
            new Question
            {
                Id = new Guid("11111111-0000-0000-0000-000000000004"),
                Text = "Which of the following antibiotics inhibits cell wall synthesis by binding to penicillin-binding proteins (PBPs)?",
                Topic = "Pharmacology",
                OptionA = "Erythromycin",
                OptionB = "Ciprofloxacin",
                OptionC = "Amoxicillin",
                OptionD = "Doxycycline",
                CorrectAnswer = "C", TimerSeconds = 120
            },
            // Neurology
            new Question
            {
                Id = new Guid("11111111-0000-0000-0000-000000000005"),
                Text = "A 70-year-old patient suddenly develops left-sided weakness and facial drooping. CT head shows no hemorrhage. What is the most appropriate immediate management?",
                Topic = "Neurology",
                OptionA = "Aspirin 300 mg immediately",
                OptionB = "IV alteplase (tPA) if within 4.5 hours of symptom onset and no contraindications",
                OptionC = "Heparin infusion",
                OptionD = "Observation and MRI in 24 hours",
                CorrectAnswer = "B", TimerSeconds = 120
            },
            new Question
            {
                Id = new Guid("11111111-0000-0000-0000-000000000006"),
                Text = "Which neurotransmitter is primarily deficient in Parkinson's disease?",
                Topic = "Neurology",
                OptionA = "Serotonin",
                OptionB = "Acetylcholine",
                OptionC = "Dopamine",
                OptionD = "GABA",
                CorrectAnswer = "C", TimerSeconds = 120
            },
            // Respiratory
            new Question
            {
                Id = new Guid("11111111-0000-0000-0000-000000000007"),
                Text = "A patient with COPD exacerbation has a PaO2 of 50 mmHg and PaCO2 of 60 mmHg on room air. What is the most appropriate initial oxygen therapy target?",
                Topic = "Respiratory Medicine",
                OptionA = "100% O2 via non-rebreather mask",
                OptionB = "SpO2 88–92% via controlled low-flow oxygen",
                OptionC = "SpO2 >98% via high-flow nasal cannula",
                OptionD = "No supplemental oxygen until ABG confirmed",
                CorrectAnswer = "B", TimerSeconds = 120
            },
            // Anatomy
            new Question
            {
                Id = new Guid("11111111-0000-0000-0000-000000000008"),
                Text = "During appendectomy, the surgeon identifies the appendix by tracing which anatomical landmark to its base?",
                Topic = "Anatomy",
                OptionA = "Ileum",
                OptionB = "Ascending colon taenia coli (tenia libera)",
                OptionC = "Sigmoid colon",
                OptionD = "Descending colon",
                CorrectAnswer = "B", TimerSeconds = 120
            }
        );
    }

    private static void SeedMockStudentsAndBatches(ModelBuilder modelBuilder)
    {
        var centerId = new Guid("CCCCCCCC-0000-0000-0000-000000000001");

        modelBuilder.Entity<Batch>().HasData(
            new Batch { Id = new Guid("BBBBBBBB-0000-0000-0000-000000000001"), Name = "Batch Alpha 2025", TrainingCenterId = centerId },
            new Batch { Id = new Guid("BBBBBBBB-0000-0000-0000-000000000002"), Name = "Batch Beta 2025",  TrainingCenterId = centerId },
            new Batch { Id = new Guid("BBBBBBBB-0000-0000-0000-000000000003"), Name = "Batch Gamma 2026", TrainingCenterId = centerId }
        );

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = new Guid("EEEEEEEE-0000-0000-0000-000000000001"), Name = "Alice Johnson",   Email = "alice@example.com",   TrainingCenterId = centerId },
            new Student { Id = new Guid("EEEEEEEE-0000-0000-0000-000000000002"), Name = "Bob Smith",       Email = "bob@example.com",     TrainingCenterId = centerId },
            new Student { Id = new Guid("EEEEEEEE-0000-0000-0000-000000000003"), Name = "Clara Davis",     Email = "clara@example.com",   TrainingCenterId = centerId },
            new Student { Id = new Guid("EEEEEEEE-0000-0000-0000-000000000004"), Name = "David Martinez",  Email = "david@example.com",   TrainingCenterId = centerId },
            // Dev student — matches student@local.dev auth account for dashboard testing
            new Student { Id = new Guid("EEEEEEEE-0000-0000-0000-000000000005"), Name = "Dev Student",     Email = "student@local.dev",   TrainingCenterId = centerId }
        );

        // Seed demo assignments for student@local.dev so the dashboard has data
        var studentDevId = new Guid("EEEEEEEE-0000-0000-0000-000000000005");
        var anatomyTestId  = new Guid("086f1e99-e73a-43e7-a7da-fb1e1a619eb3"); // Anatomy (Published)
        var cardioTestId   = new Guid("85cb0767-f713-402d-8bd8-9c4a005550a9"); // Cardiology Basics (Published)

        modelBuilder.Entity<Assignment>().HasData(
            // Pending — within the active window right now
            new Assignment
            {
                Id        = new Guid("AAAAAAAA-DDDD-0000-0000-000000000001"),
                TestId    = anatomyTestId,
                StudentId = studentDevId,
                BatchId   = null,
                StartDate = new DateTime(2026, 4, 25, 0, 0, 0, DateTimeKind.Utc),
                EndDate   = new DateTime(2026, 5, 5,  0, 0, 0, DateTimeKind.Utc),
                Status    = AssignmentStatus.Active,
                CreatedAt = new DateTime(2026, 4, 24, 0, 0, 0, DateTimeKind.Utc)
            },
            // Upcoming — starts in the future
            new Assignment
            {
                Id        = new Guid("AAAAAAAA-DDDD-0000-0000-000000000002"),
                TestId    = cardioTestId,
                StudentId = studentDevId,
                BatchId   = null,
                StartDate = new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc),
                EndDate   = new DateTime(2026, 5, 20, 0, 0, 0, DateTimeKind.Utc),
                Status    = AssignmentStatus.Active,
                CreatedAt = new DateTime(2026, 4, 24, 0, 0, 0, DateTimeKind.Utc)
            },
            // Completed
            new Assignment
            {
                Id          = new Guid("AAAAAAAA-DDDD-0000-0000-000000000003"),
                TestId      = cardioTestId,
                StudentId   = new Guid("EEEEEEEE-0000-0000-0000-000000000001"), // Alice — separate student so no unique constraint conflict
                BatchId     = null,
                StartDate   = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate     = new DateTime(2026, 4, 10, 0, 0, 0, DateTimeKind.Utc),
                Status      = AssignmentStatus.Completed,
                CreatedAt   = new DateTime(2026, 3, 28, 0, 0, 0, DateTimeKind.Utc),
                CompletedAt = new DateTime(2026, 4, 8,  0, 0, 0, DateTimeKind.Utc)
            },
            // Missed — window has passed, still Active (no expiry job yet)
            new Assignment
            {
                Id        = new Guid("AAAAAAAA-DDDD-0000-0000-000000000004"),
                TestId    = anatomyTestId,
                StudentId = new Guid("EEEEEEEE-0000-0000-0000-000000000002"), // Bob
                BatchId   = null,
                StartDate = new DateTime(2026, 4, 1,  0, 0, 0, DateTimeKind.Utc),
                EndDate   = new DateTime(2026, 4, 15, 0, 0, 0, DateTimeKind.Utc),
                Status    = AssignmentStatus.Active,
                CreatedAt = new DateTime(2026, 3, 28, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
