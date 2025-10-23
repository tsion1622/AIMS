using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class GradeLevel
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Previous Grade Level")]
    public int? PreviousGradeLevelId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("GradeLevel")]
    public virtual ICollection<Batch> Batches { get; set; } = new List<Batch>();

    [InverseProperty("PreviousGradeLevel")]
    public virtual ICollection<GradeLevel> InversePreviousGradeLevel { get; set; } = new List<GradeLevel>();

    [ForeignKey("PreviousGradeLevelId")]
    [InverseProperty("InversePreviousGradeLevel")]
    public virtual GradeLevel PreviousGradeLevel { get; set; }

    [InverseProperty("GradeLevel")]
    public virtual ICollection<StatusByMark> StatusByMarks { get; set; } = new List<StatusByMark>();

    [InverseProperty("GradeLeve")]
    public virtual ICollection<StatusByNumberOfSubject> StatusByNumberOfSubjects { get; set; } = new List<StatusByNumberOfSubject>();

    [InverseProperty("GradeLevel")]
    public virtual ICollection<StatusBySubject> StatusBySubjects { get; set; } = new List<StatusBySubject>();

    [InverseProperty("GradeLevel")]
    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
