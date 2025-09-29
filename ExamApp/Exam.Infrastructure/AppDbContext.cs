using Microsoft.EntityFrameworkCore;
using Exam.Infrastructure.Entities;
using Exam.Domain;

namespace Exam.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<ExamEntity> Exams => Set<ExamEntity>();

    public DbSet<QuestionEntity> Questions => Set<QuestionEntity>();
    public DbSet<ChoiceEntity> Choices => Set<ChoiceEntity>();

    public DbSet<ExamAttemptEntity> Attempts => Set<ExamAttemptEntity>();

    public DbSet<AnswerEntity> Answers => Set<AnswerEntity>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<User>(u =>
        {
            u.HasKey(x => x.Id);
            u.Property(x => x.Username).IsRequired().HasMaxLength(50);
            u.Property(x => x.Email).IsRequired();
        });

        b.Entity<ExamEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(100);

            e.HasOne<User>()
             .WithMany(u => u.Exams)
             .HasForeignKey(x => x.OwnerUserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<QuestionEntity>(q =>
        {

            q.HasKey(x => x.Id);
            q.Property(x => x.Id).ValueGeneratedOnAdd();
            q.Property(x => x.Text).IsRequired().HasMaxLength(300);

            q.HasOne<ExamEntity>()
            .WithMany()
            .HasForeignKey(x => x.ExamId)
            .OnDelete(DeleteBehavior.Cascade);
            // q.ToTable("Questions");
        });

        b.Entity<ChoiceEntity>(c =>
        {
            c.HasKey(x => x.Id);
            c.Property(x => x.Id).ValueGeneratedOnAdd();
            c.Property(x => x.Text).IsRequired().HasMaxLength(200);

            c.HasOne<QuestionEntity>()
            .WithMany()
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);
            // c.ToTable("Choice");

        });

        b.Entity<ExamAttemptEntity>(a =>
        {
            a.HasKey(x => x.Id);
            a.Property(x => x.Score).HasPrecision(5, 2);
            a.HasOne<ExamEntity>()
            .WithMany()
            .HasForeignKey(x => x.ExamId)
            .OnDelete(DeleteBehavior.Cascade);

            a.HasOne<Exam.Infrastructure.Entities.User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);



        });

        b.Entity<AnswerEntity>(ans =>
        {
            ans.HasKey(x => x.Id);
            ans.HasOne<ExamAttemptEntity>()
            .WithMany()
            .HasForeignKey(x => x.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);

            ans.HasOne<QuestionEntity>()
      .WithMany()
      .HasForeignKey(x => x.QuestionId)
      .OnDelete(DeleteBehavior.Cascade);

            ans.HasOne<ChoiceEntity>()
               .WithMany()
               .HasForeignKey(x => x.ChoiceId)
               .OnDelete(DeleteBehavior.Cascade);
        });

    }
}
