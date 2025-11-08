using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;
using StudyMate_AI.Domain.Entities;

namespace StudyMate_AI.Infrastructure.Data;

public partial class StudyMateContext : Microsoft.EntityFrameworkCore.DbContext
{
    public StudyMateContext()
    {
    }

    public StudyMateContext(DbContextOptions<StudyMateContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Conceptmap> Conceptmaps { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<Flashcard> Flashcards { get; set; }

    public virtual DbSet<Flashcardreview> Flashcardreviews { get; set; }

    public virtual DbSet<Mindmap> Mindmaps { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<Quiz> Quizzes { get; set; }

    public virtual DbSet<Quizattempt> Quizattempts { get; set; }

    public virtual DbSet<Studysession> Studysessions { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<Summary> Summaries { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // La configuración se realiza a través del constructor que acepta options
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Conceptmap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.AiModelUsed).HasDefaultValueSql("'Gemini 1.5 Pro'");
            entity.Property(e => e.EdgesJson).HasComment("Relaciones entre nodos");
            entity.Property(e => e.GeneratedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.JsonSchemaVersion).HasDefaultValueSql("'1.0'");
            entity.Property(e => e.NodesJson).HasComment("Nodos del mapa conceptual");

            entity.HasOne(d => d.Document).WithMany(p => p.Conceptmaps).HasConstraintName("conceptmap_ibfk_1");
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.FileType).HasComment("PDF, DOCX, PPTX, TXT");
            entity.Property(e => e.Language).HasDefaultValueSql("'es'");
            entity.Property(e => e.ProcessingStatus)
                .HasDefaultValueSql("'Pending'")
                .HasComment("Pending, Completed, Failed");
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Subject).WithMany(p => p.Documents).HasConstraintName("document_ibfk_1");
        });

        modelBuilder.Entity<Flashcard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Difficulty).HasComment("Easy, Medium, Hard");
            entity.Property(e => e.EaseFactor).HasDefaultValueSql("'2.5'");
            entity.Property(e => e.IntervalDays).HasDefaultValueSql("'0'");
            entity.Property(e => e.IsManuallyEdited).HasDefaultValueSql("'0'");
            entity.Property(e => e.ReviewCount).HasDefaultValueSql("'0'");

            entity.HasOne(d => d.Document).WithMany(p => p.Flashcards).HasConstraintName("flashcard_ibfk_1");
        });

        modelBuilder.Entity<Flashcardreview>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.Rating).HasComment("Easy, Medium, Hard, Again");
            entity.Property(e => e.ReviewedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Flashcard).WithMany(p => p.Flashcardreviews).HasConstraintName("flashcardreview_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.Flashcardreviews).HasConstraintName("flashcardreview_ibfk_2");
        });

        modelBuilder.Entity<Mindmap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.AiModelUsed).HasDefaultValueSql("'Gemini 1.5 Pro'");
            entity.Property(e => e.GeneratedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.JsonSchemaVersion).HasDefaultValueSql("'1.0'");
            entity.Property(e => e.NodesJson).HasComment("Estructura JSON del mapa mental");

            entity.HasOne(d => d.Document).WithMany(p => p.Mindmaps).HasConstraintName("mindmap_ibfk_1");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.OptionsJson).HasComment("JSON con las opciones para multiple choice");
            entity.Property(e => e.Points).HasDefaultValueSql("'1'");
            entity.Property(e => e.QuestionType).HasComment("MultipleChoice, TrueFalse, ShortAnswer");

            entity.HasOne(d => d.Quiz).WithMany(p => p.Questions).HasConstraintName("question_ibfk_1");
        });

        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.GeneratedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");

            entity.HasOne(d => d.Document).WithMany(p => p.Quizzes).HasConstraintName("quiz_ibfk_1");
        });

        modelBuilder.Entity<Quizattempt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.AnswersJson).HasComment("JSON con todas las respuestas del usuario");
            entity.Property(e => e.IsLatest).HasDefaultValueSql("'1'");

            entity.HasOne(d => d.Quiz).WithMany(p => p.Quizattempts).HasConstraintName("quizattempt_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.Quizattempts).HasConstraintName("quizattempt_ibfk_2");
        });

        modelBuilder.Entity<Studysession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.ActivityType).HasComment("Flashcards, Quiz, Reading, etc.");
            entity.Property(e => e.StartedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Document).WithMany(p => p.Studysessions)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("studysession_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.Studysessions).HasConstraintName("studysession_ibfk_1");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.Color).HasComment("Código hexadecimal: #3B82F6");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Icon).HasComment("Emoji o nombre de icono");
            entity.Property(e => e.IsArchived).HasDefaultValueSql("'0'");
            entity.Property(e => e.OrderIndex).HasDefaultValueSql("'0'");

            entity.HasOne(d => d.User).WithMany(p => p.Subjects).HasConstraintName("subject_ibfk_1");
        });

        modelBuilder.Entity<Summary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.AiModelUsed).HasDefaultValueSql("'Gemini 1.5 Pro'");
            entity.Property(e => e.GeneratedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsFavorite).HasDefaultValueSql("'0'");
            entity.Property(e => e.RegenerationCount).HasDefaultValueSql("'0'");
            entity.Property(e => e.Type).HasComment("Brief, Detailed, KeyConcepts");

            entity.HasOne(d => d.Document).WithMany(p => p.Summaries).HasConstraintName("summary_ibfk_1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EducationLevel).HasComment("Universidad, Secundaria, Profesional");
            entity.Property(e => e.GoogleId).HasComment("ID único de Google OAuth");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.PlanType).HasDefaultValueSql("'Free'");
            entity.Property(e => e.Role).HasDefaultValueSql("'Student'");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
