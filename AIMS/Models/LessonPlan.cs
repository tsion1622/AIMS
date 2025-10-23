using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class LessonPlan
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Allocation")]
    public int AllocationId { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Chapter")]
    public string Chapter { get; set; }

    [Required]
    [StringLength(150)]
    [DisplayName("Title")]
    public string Title { get; set; }

    [Column(TypeName = "ntext")]
    [DisplayName("Objectives")]
    public string Objectives { get; set; }

    [Column(TypeName = "ntext")]
    [DisplayName("Outcomes")]
    public string Outcomes { get; set; }

    [DisplayName("From Date")]
    public DateOnly FromDate { get; set; }

    [DisplayName("To Date")]
    public DateOnly ToDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("AllocationId")]
    [InverseProperty("LessonPlans")]
    public virtual InstructorAllocation Allocation { get; set; }
}
