using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class AcademicInstitution
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Country")]
    public int? CountryId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("CountryId")]
    [InverseProperty("AcademicInstitutions")]
    public virtual Country Country { get; set; }

    [InverseProperty("AcademicInstitution")]
    public virtual ICollection<EmployeeEducationalBackground> EmployeeEducationalBackgrounds { get; set; } = new List<EmployeeEducationalBackground>();
}
