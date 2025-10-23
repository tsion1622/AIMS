using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeEducationalBackground
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [DisplayName("Filed Of Study")]
    public int FiledOfStudyId { get; set; }

    [DisplayName("Educational Level")]
    public int EducationalLevelId { get; set; }

    [DisplayName("Academic Institution")]
    public int AcademicInstitutionId { get; set; }

    [Required]
    [StringLength(10)]
    [DisplayName("Graduation Year")]
    public string GraduationYear { get; set; }

    [DisplayName("Mark Scored")]
    public double? MarkScored { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("AcademicInstitutionId")]
    [InverseProperty("EmployeeEducationalBackgrounds")]
    public virtual AcademicInstitution AcademicInstitution { get; set; }

    [ForeignKey("EducationalLevelId")]
    [InverseProperty("EmployeeEducationalBackgrounds")]
    public virtual EducationalLevel EducationalLevel { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeEducationalBackgrounds")]
    public virtual Employee Employee { get; set; }

    [ForeignKey("FiledOfStudyId")]
    [InverseProperty("EmployeeEducationalBackgrounds")]
    public virtual FieldOfStudy FiledOfStudy { get; set; }
}
