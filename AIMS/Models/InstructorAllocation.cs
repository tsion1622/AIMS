using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class InstructorAllocation
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Batch")]
    public int BatchId { get; set; }

    [DisplayName("Section")]
    public int SectionId { get; set; }

    [DisplayName("Subject")]
    public int SubjectId { get; set; }

    [DisplayName("User")]
    public int UserId { get; set; }

    [DisplayName("Semester")]
    public int SemesterId { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Allocated Date")]
    public DateTime AllocatedDate { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }


    [ForeignKey("ActionBy")]
    [InverseProperty("InstructorAllocationActionByNavigations")]
    public virtual Employee ActionByNavigation { get; set; }

    [InverseProperty("Allocation")]
    public virtual ICollection<AllocationStudent> AllocationStudents { get; set; } = new List<AllocationStudent>();

    [InverseProperty("Allocation")]
    public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();

    [ForeignKey("BatchId")]
    [InverseProperty("InstructorAllocations")]
    public virtual Batch Batch { get; set; }

    [InverseProperty("InstructionAllocation")]
    public virtual ICollection<GradeSubmission> GradeSubmissions { get; set; } = new List<GradeSubmission>();

    [InverseProperty("Allocation")]
    public virtual ICollection<LessonPlan> LessonPlans { get; set; } = new List<LessonPlan>();

    [ForeignKey("SectionId")]
    [InverseProperty("InstructorAllocations")]
    public virtual BatchSection Section { get; set; }

    [ForeignKey("SemesterId")]
    [InverseProperty("InstructorAllocations")]
    public virtual Semester Semester { get; set; }

    [ForeignKey("SubjectId")]
    [InverseProperty("InstructorAllocations")]
    public virtual Subject Subject { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("InstructorAllocationUsers")]
    public virtual Employee User { get; set; }

    [InverseProperty("InstructorAllocation")]
    public virtual ICollection<StudentAttendance> StudentAttendances { get; set; } = new List<StudentAttendance>();
}
