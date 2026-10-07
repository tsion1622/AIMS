using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StudentAttendance
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student Batch")]
    public int StudentBatchId { get; set; }

    [DisplayName("Semester")]
    public int SemesterId { get; set; }

    [DisplayName("Date")]
    public DateOnly Date { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("StudentAttendances")]
    public virtual Employee ActionByNavigation { get; set; }

    [ForeignKey("SemesterId")]
    [InverseProperty("StudentAttendances")]
    public virtual Semester Semester { get; set; }

    [ForeignKey("StudentBatchId")]
    [InverseProperty("StudentAttendances")]
    public virtual StudentBatch StudentBatch { get; set; }

    [DisplayName("Instructor Allocation")]
    public int? InstructorAllocationId { get; set; }

    [ForeignKey("InstructorAllocationId")]
    [InverseProperty("StudentAttendances")]
    public virtual InstructorAllocation InstructorAllocation { get; set; }
}
