using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeAward
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [Required]
    [StringLength(250)]
    [DisplayName("Award Title")]
    public string AwardTitle { get; set; }

    [Required]
    [StringLength(250)]
    [DisplayName("Award From")]
    public string AwardFrom { get; set; }

    [DisplayName("Awarded Date")]
    public DateOnly AwardedDate { get; set; }

    [DisplayName("Award Level")]
    public int AwardLevelId { get; set; }

    [DisplayName("Memo")]
    public string Memo { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("AwardLevelId")]
    [InverseProperty("EmployeeAwards")]
    public virtual AwardLevel AwardLevel { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeAwards")]
    public virtual Employee Employee { get; set; }
}
