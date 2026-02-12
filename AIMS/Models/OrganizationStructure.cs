using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class OrganizationStructure
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(250)]
    [DisplayName("Title")]
    public string Title { get; set; }

    [Column(TypeName = "ntext")]
    [DisplayName("Description")]
    public string Description { get; set; }

    [DisplayName("Academic Year")]
    public int? AcademicYearId { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Applied Date")]
    public DateTime? AppliedDate { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("AcademicYearId")]
    [InverseProperty("OrganizationStructures")]
    public virtual AcademicYear AcademicYear { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("OrganizationStructures")]
    public virtual Employee ActionByNavigation { get; set; }

    [InverseProperty("OrganizationStructure")]
    public virtual ICollection<BranchDepartment> BranchDepartments { get; set; } = new List<BranchDepartment>();
}
