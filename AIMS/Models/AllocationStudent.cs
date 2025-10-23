using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class AllocationStudent
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student Batch")]
    public int StudentBatchId { get; set; }

    [DisplayName("Allocation")]
    public int AllocationId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("AllocationId")]
    [InverseProperty("AllocationStudents")]
    public virtual InstructorAllocation Allocation { get; set; }

    [ForeignKey("StudentBatchId")]
    [InverseProperty("AllocationStudents")]
    public virtual StudentBatch StudentBatch { get; set; }
}
