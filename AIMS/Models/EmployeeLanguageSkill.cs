using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeLanguageSkill
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [DisplayName("Language")]
    public int LanguageId { get; set; }

    [DisplayName("Is Primary")]
    public bool IsPrimary { get; set; }

    [Required]
    [StringLength(15)]
    [DisplayName("Reading")]
    public string Reading { get; set; }

    [Required]
    [StringLength(15)]
    [DisplayName("Writing")]
    public string Writing { get; set; }

    [Required]
    [StringLength(15)]
    [DisplayName("Speaking")]
    public string Speaking { get; set; }

    [Required]
    [StringLength(15)]
    [DisplayName("Listening")]
    public string Listening { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeLanguageSkills")]
    public virtual Employee Employee { get; set; }

    [ForeignKey("LanguageId")]
    [InverseProperty("EmployeeLanguageSkills")]
    public virtual Language Language { get; set; }
}
