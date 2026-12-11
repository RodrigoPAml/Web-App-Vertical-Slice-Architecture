using System;
using System.Collections.Generic;
using TasksManager.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace TasksManager.Database.Context;

public partial class TasksManagerDbContext : DbContext
{
    public TasksManagerDbContext(DbContextOptions<TasksManagerDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Board> Boards { get; set; }

    public virtual DbSet<BoardStep> BoardSteps { get; set; }

    public virtual DbSet<HttpRequestLog> HttpRequestLogs { get; set; }

    public virtual DbSet<Log> Logs { get; set; }

    public virtual DbSet<LogDetail> LogDetails { get; set; }

    public virtual DbSet<RevokedToken> RevokedTokens { get; set; }

    public virtual DbSet<TaskItem> Tasks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserBoard> UserBoards { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email, "IX_Users_Email");

            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.Active).HasDefaultValue(true);
            entity.Property(e => e.Profile).HasDefaultValue(0);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Password).IsRequired();
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.InverseCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Users_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.InverseUpdatedByNavigation)
                .HasForeignKey(d => d.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Users_UpdatedBy");
        });

        modelBuilder.Entity<Board>(entity =>
        {
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.BoardCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Boards_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.BoardUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Boards_UpdatedBy");
        });

        modelBuilder.Entity<UserBoard>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.BoardId }).HasName("PK_UserBoards");

            entity.HasIndex(e => e.BoardId, "IX_UserBoards_BoardId");

            entity.Property(e => e.AccessLevel).HasDefaultValue(0);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.User).WithMany(p => p.UserBoards)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_UserBoards_User");

            entity.HasOne(d => d.Board).WithMany(p => p.UserBoards)
                .HasForeignKey(d => d.BoardId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_UserBoards_Board");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.UserBoardCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_UserBoards_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.UserBoardUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_UserBoards_UpdatedBy");
        });

        modelBuilder.Entity<BoardStep>(entity =>
        {
            entity.HasIndex(e => e.BoardId, "IX_BoardSteps_BoardId");

            entity.HasIndex(e => new { e.BoardId, e.Order }, "UQ_BoardSteps_Board_Order")
                .IsUnique()
                .HasFilter("(\"Deleted\" = false)");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Board).WithMany(p => p.BoardSteps)
                .HasForeignKey(d => d.BoardId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_BoardSteps_Board");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.BoardStepCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_BoardSteps_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.BoardStepUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_BoardSteps_UpdatedBy");
        });

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("Tasks");

            entity.HasIndex(e => e.BoardId, "IX_Tasks_BoardId");

            entity.HasIndex(e => e.StepId, "IX_Tasks_StepId");

            entity.HasIndex(e => e.AssigneeId, "IX_Tasks_AssigneeId");

            entity.Property(e => e.DueDate).HasColumnType("date");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.Board).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.BoardId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Tasks_Board");

            entity.HasOne(d => d.Step).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.StepId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Tasks_Step");

            entity.HasOne(d => d.Assignee).WithMany()
                .HasForeignKey(d => d.AssigneeId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Tasks_Assignee");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TaskCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Tasks_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.TaskUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Tasks_UpdatedBy");
        });

        modelBuilder.Entity<Log>(entity =>
        {
            entity.HasIndex(e => e.AffectedBoardId, "IX_Logs_AffectedBoardId");
            entity.HasIndex(e => e.AffectedTaskId, "IX_Logs_AffectedTaskId");
            entity.HasIndex(e => e.AffectedUserId, "IX_Logs_AffectedUserId");
            entity.HasIndex(e => e.CreatedAt, "IX_Logs_CreatedAt");
            entity.HasIndex(e => e.ResponsibleId, "IX_Logs_ResponsibleId");
            entity.HasIndex(e => e.Severity, "IX_Logs_Severity");
            entity.HasIndex(e => e.SubType, "IX_Logs_SubType");
            entity.HasIndex(e => e.Type, "IX_Logs_Type");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.IpAddress).HasMaxLength(45);
            entity.Property(e => e.Message).IsRequired();

            entity.HasOne(d => d.AffectedUser).WithMany(p => p.LogAffectedUsers)
                .HasForeignKey(d => d.AffectedUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Logs_AffectedUserId");

            entity.HasOne(d => d.AffectedBoard).WithMany(p => p.Logs)
                .HasForeignKey(d => d.AffectedBoardId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Logs_AffectedBoardId");

            entity.HasOne(d => d.AffectedTask).WithMany(p => p.Logs)
                .HasForeignKey(d => d.AffectedTaskId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Logs_AffectedTaskId");

            entity.HasOne(d => d.Responsible).WithMany(p => p.LogResponsibles)
                .HasForeignKey(d => d.ResponsibleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Logs_ResponsibleId");
        });

        modelBuilder.Entity<LogDetail>(entity =>
        {
            entity.HasIndex(e => e.LogId, "IX_LogDetails_LogId");

            entity.Property(e => e.Details).IsRequired();
            entity.Property(e => e.DetailsDataType)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasOne(d => d.Log).WithMany(p => p.LogDetails)
                .HasForeignKey(d => d.LogId)
                .HasConstraintName("FK_LogDetails_Log");
        });

        modelBuilder.Entity<HttpRequestLog>(entity =>
        {
            entity.HasIndex(e => e.CreatedAt, "IX_HttpRequestLogs_CreatedAt");
            entity.HasIndex(e => e.StatusCode, "IX_HttpRequestLogs_StatusCode");
            entity.HasIndex(e => e.UserId, "IX_HttpRequestLogs_UserId");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.Ip).HasMaxLength(45);
            entity.Property(e => e.Method)
                .IsRequired()
                .HasMaxLength(10);
            entity.Property(e => e.Origin).HasMaxLength(500);
            entity.Property(e => e.Path)
                .IsRequired()
                .HasMaxLength(2000);
            entity.Property(e => e.UserEmail).HasMaxLength(255);

            entity.HasOne(d => d.User).WithMany(p => p.HttpRequestLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_HttpRequestLogs_User");
        });

        modelBuilder.Entity<RevokedToken>(entity =>
        {
            entity.HasKey(e => e.Jti).HasName("PK_RevokedTokens");

            entity.HasIndex(e => e.ExpiresAt, "IX_RevokedTokens_ExpiresAt");

            entity.Property(e => e.Jti).HasMaxLength(64);
            entity.Property(e => e.ExpiresAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.RevokedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.User).WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_RevokedTokens_User");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
