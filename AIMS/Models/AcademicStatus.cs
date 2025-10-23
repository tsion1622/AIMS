using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class AcademicStatus
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(15)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Is Pass")]
    public bool IsPass { get; set; }

    [DisplayName("Is Warning")]
    public bool IsWarning { get; set; }

    [DisplayName("Is Fail")]
    public bool IsFail { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("AcademicStatus")]
    public virtual ICollection<StudentSemesterMark> StudentSemesterMarks { get; set; } = new List<StudentSemesterMark>();

    [InverseProperty("AcademicStatus")]
    public virtual ICollection<StudentYearMark> StudentYearMarks { get; set; } = new List<StudentYearMark>();
}
