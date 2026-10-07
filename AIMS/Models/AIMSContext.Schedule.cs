using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class AIMSContext
{
    public virtual DbSet<Schedule> Schedules { get; set; }
    public virtual DbSet<ExamSession> ExamSessions { get; set; }
    public virtual DbSet<ExaminerAllocation> ExaminerAllocations { get; set; }
    public virtual DbSet<ClassSchedule> ClassSchedules { get; set; }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // Schedule (existing)
        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.Batch)
                .WithMany()
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Schedules_Batches");

            entity.HasOne(d => d.Section)
                .WithMany()
                .HasForeignKey(d => d.SectionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Schedules_BatchSections");

            entity.HasOne(d => d.Subject)
                .WithMany()
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Schedules_Subjects");

            entity.HasOne(d => d.Semester)
                .WithMany()
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Schedules_Semesters");

            entity.HasOne(d => d.Instructor)
                .WithMany()
                .HasForeignKey(d => d.InstructorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Schedules_Employees_Instructor");

            entity.HasOne(d => d.ActionByNavigation)
                .WithMany()
                .HasForeignKey(d => d.ActionBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Schedules_Employees_ActionBy");
        });

        // ExamSession
        modelBuilder.Entity<ExamSession>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.Semester)
                .WithMany()
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ExamSessions_Semesters");

            entity.HasOne(d => d.Batch)
                .WithMany()
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ExamSessions_Batches");

            entity.HasOne(d => d.ActionByNavigation)
                .WithMany()
                .HasForeignKey(d => d.ActionBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ExamSessions_Employees_ActionBy");
        });

        // ExaminerAllocation
        modelBuilder.Entity<ExaminerAllocation>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.ExamSession)
                .WithMany(p => p.ExaminerAllocations)
                .HasForeignKey(d => d.ExamSessionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ExaminerAllocations_ExamSessions");

            entity.HasOne(d => d.Subject)
                .WithMany()
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ExaminerAllocations_Subjects");

            entity.HasOne(d => d.Section)
                .WithMany()
                .HasForeignKey(d => d.SectionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ExaminerAllocations_BatchSections");

            entity.HasOne(d => d.Examiner)
                .WithMany()
                .HasForeignKey(d => d.ExaminerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ExaminerAllocations_Employees_Examiner");

            entity.HasOne(d => d.ActionByNavigation)
                .WithMany()
                .HasForeignKey(d => d.ActionBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ExaminerAllocations_Employees_ActionBy");
        });

        // ClassSchedule
        modelBuilder.Entity<ClassSchedule>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.Batch)
                .WithMany()
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ClassSchedules_Batches");

            entity.HasOne(d => d.Section)
                .WithMany()
                .HasForeignKey(d => d.SectionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ClassSchedules_BatchSections");

            entity.HasOne(d => d.Semester)
                .WithMany()
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ClassSchedules_Semesters");

            entity.HasOne(d => d.Subject)
                .WithMany()
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ClassSchedules_Subjects");

            entity.HasOne(d => d.ActionByNavigation)
                .WithMany()
                .HasForeignKey(d => d.ActionBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ClassSchedules_Employees_ActionBy");
        });
    }
}
