using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StudentBatch
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student")]
    public int StudentId { get; set; }

    [DisplayName("Batch")]
    public int BatchId { get; set; }

    [DisplayName("Section")]
    public int? SectionId { get; set; }

    [StringLength(10)]
    [DisplayName("Class Number")]
    public string ClassNumber { get; set; }

    [DisplayName("Student Statuse")]
    public int StudentStatuseId { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("StudentBatches")]
    public virtual Employee ActionByNavigation { get; set; }

    [InverseProperty("StudentBatch")]
    public virtual ICollection<AllocationStudent> AllocationStudents { get; set; } = new List<AllocationStudent>();

    [InverseProperty("StudentBatch")]
    public virtual ICollection<AssessmentResult> AssessmentResults { get; set; } = new List<AssessmentResult>();

    [ForeignKey("BatchId")]
    [InverseProperty("StudentBatches")]
    public virtual Batch Batch { get; set; }

    [ForeignKey("SectionId")]
    [InverseProperty("StudentBatches")]
    public virtual BatchSection Section { get; set; }

    [ForeignKey("StudentId")]
    [InverseProperty("StudentBatches")]
    public virtual Student Student { get; set; }

    [InverseProperty("StudentBatch")]
    public virtual ICollection<StudentAttendance> StudentAttendances { get; set; } = new List<StudentAttendance>();

    [InverseProperty("StudentBatch")]
    public virtual ICollection<StudentGrade> StudentGrades { get; set; } = new List<StudentGrade>();

    [InverseProperty("StudentBatch")]
    public virtual ICollection<StudentPayment> StudentPayments { get; set; } = new List<StudentPayment>();

    [InverseProperty("StudentBatch")]
    public virtual ICollection<StudentRequiredFee> StudentRequiredFees { get; set; } = new List<StudentRequiredFee>();

    [InverseProperty("StudentBatch")]
    public virtual ICollection<StudentSemesterMark> StudentSemesterMarks { get; set; } = new List<StudentSemesterMark>();

    [ForeignKey("StudentStatuseId")]
    [InverseProperty("StudentBatches")]
    public virtual StudentStatus StudentStatuse { get; set; }

    [InverseProperty("StudentBatch")]
    public virtual ICollection<StudentYearMark> StudentYearMarks { get; set; } = new List<StudentYearMark>();
}
