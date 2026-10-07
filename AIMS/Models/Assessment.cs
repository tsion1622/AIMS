using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Assessment
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Assessment Type")]
    public int AssessmentTypeId { get; set; }

    [DisplayName("Allocation")]
    public int AllocationId { get; set; }

    [DisplayName("Weight")]
    public double Weight { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }


    [ForeignKey("AllocationId")]
    [InverseProperty("Assessments")]
    public virtual InstructorAllocation Allocation { get; set; }

    [InverseProperty("Assessment")]
    public virtual ICollection<AssessmentResult> AssessmentResults { get; set; } = new List<AssessmentResult>();

    [ForeignKey("AssessmentTypeId")]
    [InverseProperty("Assessments")]
    public virtual AssessmentType AssessmentType { get; set; }
}
