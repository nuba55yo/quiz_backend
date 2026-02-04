using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Quiz.Infrastructure.Persistence.Entities;

namespace Quiz.Infrastructure.Persistence;

public partial class QuizDbContext : DbContext
{
    public QuizDbContext(DbContextOptions<QuizDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<attempt> attempts { get; set; }

    public virtual DbSet<attempt_answer> attempt_answers { get; set; }

    public virtual DbSet<exam> exams { get; set; }

    public virtual DbSet<exam_version> exam_versions { get; set; }

    public virtual DbSet<option> options { get; set; }

    public virtual DbSet<question> questions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<attempt>(entity =>
        {
            entity.HasKey(e => e.attempt_id).HasName("attempts_pkey");

            entity.Property(e => e.attempt_id).ValueGeneratedNever();
            entity.Property(e => e.started_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.exam_version).WithMany(p => p.attempts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("attempts_exam_version_id_fkey");
        });

        modelBuilder.Entity<attempt_answer>(entity =>
        {
            entity.HasKey(e => e.attempt_answer_id).HasName("attempt_answers_pkey");

            entity.Property(e => e.attempt_answer_id).ValueGeneratedNever();
            entity.Property(e => e.answered_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.attempt).WithMany(p => p.attempt_answers).HasConstraintName("attempt_answers_attempt_id_fkey");

            entity.HasOne(d => d.question).WithMany(p => p.attempt_answers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("attempt_answers_question_id_fkey");

            entity.HasOne(d => d.selected_option).WithMany(p => p.attempt_answers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("attempt_answers_selected_option_id_fkey");
        });

        modelBuilder.Entity<exam>(entity =>
        {
            entity.HasKey(e => e.exam_id).HasName("exams_pkey");

            entity.Property(e => e.exam_id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_active).HasDefaultValue(true);
        });

        modelBuilder.Entity<exam_version>(entity =>
        {
            entity.HasKey(e => e.exam_version_id).HasName("exam_versions_pkey");

            entity.Property(e => e.exam_version_id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.status).HasDefaultValueSql("'draft'::character varying");

            entity.HasOne(d => d.exam).WithMany(p => p.exam_versions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("exam_versions_exam_id_fkey");
        });

        modelBuilder.Entity<option>(entity =>
        {
            entity.HasKey(e => e.option_id).HasName("options_pkey");

            entity.Property(e => e.option_id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_correct).HasDefaultValue(false);

            entity.HasOne(d => d.question).WithMany(p => p.options)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("options_question_id_fkey");
        });

        modelBuilder.Entity<question>(entity =>
        {
            entity.HasKey(e => e.question_id).HasName("questions_pkey");

            entity.Property(e => e.question_id).ValueGeneratedNever();
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.question_type).HasDefaultValueSql("'single_choice'::character varying");
            entity.Property(e => e.score).HasDefaultValue(1);

            entity.HasOne(d => d.exam_version).WithMany(p => p.questions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("questions_exam_version_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
