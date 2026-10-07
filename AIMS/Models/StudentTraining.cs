using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

[Index("AcademicYearId", Name = "IX_StudentTrainings_AcademicYearId")]
[Index("ApprovedBy", Name = "IX_StudentTrainings_ApprovedBy")]
[Index("FiscalYearId", Name = "IX_StudentTrainings_FiscalYearId")]
[Index("IsActive", Name = "IX_StudentTrainings_IsActive")]
[Index("IsCompleted", Name = "IX_StudentTrainings_IsCompleted")]
[Index("IsDeleted", Name = "IX_StudentTrainings_IsDeleted")]
[Index("RegisteredBy", Name = "IX_StudentTrainings_RegisteredBy")]
[Index("RegisteredDate", Name = "IX_StudentTrainings_RegisteredDate")]
[Index("StudentId", Name = "IX_StudentTrainings_StudentId")]
[Index("TrainingId", Name = "IX_StudentTrainings_TrainingId")]
public partial class StudentTraining
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student")]
    public int StudentId { get; set; }

    [DisplayName("Training")]
    public int TrainingId { get; set; }

    [DisplayName("Fiscal Year")]
    public int FiscalYearId { get; set; }

    [DisplayName("Registered Date")]
    public DateTime RegisteredDate { get; set; }

    [DisplayName("Registered By")]
    public int? RegisteredBy { get; set; }

    [DisplayName("Is Completed")]
    public bool IsCompleted { get; set; }

    [DisplayName("Completed Date")]
    public DateTime? CompletedDate { get; set; }

    [DisplayName("Approved By")]
    public int? ApprovedBy { get; set; }

    [DisplayName("Approved Date")]
    public DateTime? ApprovedDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [DisplayName("Academic Year")]
    public int AcademicYearId { get; set; }

    [ForeignKey("StudentId")]
    public virtual Student Student { get; set; }

    [ForeignKey("TrainingId")]
    public virtual Training Training { get; set; }

    [ForeignKey("AcademicYearId")]
    public virtual AcademicYear AcademicYear { get; set; }

    // Assuming FiscalYear model exists, if not, EF might complain, but FiscalYear usually maps to something like Semester or Year.
    // Let me check if FiscalYear model exists. If not, I won't add it. Let's just add Student and Training for now to avoid errors.

}
