using Microsoft.EntityFrameworkCore;
using Exam.Domain;

namespace Exam.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<ExamEntity> Exams => Set<ExamEntity>();

    public DbSet<QuestionEntity> Questions => Set<QuestionEntity>();
    public DbSet<ChoiceEntity> Choices => Set<ChoiceEntity>();

    public DbSet<ExamAttemptEntity> Attempts => Set<ExamAttemptEntity>();

    public DbSet<AnswerEntity> Answers => Set<AnswerEntity>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<UserEntity>(u =>
        {
            u.HasKey(x => x.Id);
            u.Property(x => x.Username).IsRequired().HasMaxLength(50);
            u.Property(x => x.Email).IsRequired();
            u.Property(x => x.PasswordHash).IsRequired();   // <-- EKLE

            u.HasIndex(x => x.Username).IsUnique();
        });

        b.Entity<ExamEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(100);

            e.HasOne(x => x.OwnerUser)          // <-- navigation kullan
             .WithMany(u => u.Exams)
             .HasForeignKey(x => x.OwnerUserId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<QuestionEntity>(q =>
        {
            q.HasKey(x => x.Id);
            q.Property(x => x.Text).IsRequired().HasMaxLength(300);

            q.HasOne(x => x.Exam)
             .WithMany(e => e.Questions)
             .HasForeignKey(x => x.ExamId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<ChoiceEntity>(c =>
        {
            c.HasKey(x => x.Id);
            c.Property(x => x.Text).IsRequired().HasMaxLength(200);
            c.Property(x => x.IsCorrect).IsRequired();

            c.HasOne(x => x.Question)
             .WithMany(q => q.Choices)
             .HasForeignKey(x => x.QuestionId)
             .OnDelete(DeleteBehavior.Cascade);

            // (opsiyonel) her soruda tek doğru şık
            c.HasIndex(x => new { x.QuestionId, x.IsCorrect })
             .HasFilter("\"IsCorrect\" = TRUE")
             .IsUnique();
        });

        b.Entity<ExamAttemptEntity>(a =>
        {
            a.HasKey(x => x.Id);
            a.Property(x => x.Score).HasPrecision(5, 2);

            a.HasOne(x => x.Exam)
             .WithMany(e => e.Attempts)
             .HasForeignKey(x => x.ExamId)
             .OnDelete(DeleteBehavior.Cascade);

            a.HasOne(x => x.User)
             .WithMany(u => u.Attempts)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            // (opsiyonel) aynı kullanıcı aynı sınavı 1 kez:
            // a.HasIndex(x => new { x.ExamId, x.UserId }).IsUnique();
        });

        b.Entity<AnswerEntity>(ans =>
        {
            ans.HasKey(x => x.Id);

            ans.HasOne(x => x.Attempt)
               .WithMany(a => a.Answers)
               .HasForeignKey(x => x.AttemptId)
               .OnDelete(DeleteBehavior.Cascade);

            // çoklu cascade path riskine karşı Restrict
            ans.HasOne(x => x.Question)
               .WithMany(q => q.Answers)
               .HasForeignKey(x => x.QuestionId)
               .OnDelete(DeleteBehavior.Restrict);

            ans.HasOne(x => x.Choice)
               .WithMany()
               .HasForeignKey(x => x.ChoiceId)
               .OnDelete(DeleteBehavior.Restrict);

            // bir attempt’ta aynı soruya tek cevap
            ans.HasIndex(x => new { x.AttemptId, x.QuestionId }).IsUnique();
        });

        // dev için küçük seed (OwnerUserId=1 kullan)
      /*  b.Entity<UserEntity>().HasData(new UserEntity
        {
            Id = 1,
            Username = "ali",
            Email = "ali@example.com",
            PasswordHash = "seed" // DEV: geçici bir değer
        }); */
    }

}
