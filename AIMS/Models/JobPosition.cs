using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class JobPosition
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Branch Department")]
    public int BranchDepartmentId { get; set; }

    [DisplayName("Job Title")]
    public int JobTitleId { get; set; }

    [DisplayName("Rank")]
    public int RankId { get; set; }

    [DisplayName("Required Number")]
    public int RequiredNumber { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("BranchDepartmentId")]
    [InverseProperty("JobPositions")]
    public virtual BranchDepartment BranchDepartment { get; set; }

    [InverseProperty("JobPosition")]
    public virtual ICollection<JobDescription> JobDescriptions { get; set; } = new List<JobDescription>();

    [InverseProperty("JobPosition")]
    public virtual ICollection<JobPositionSalary> JobPositionSalaries { get; set; } = new List<JobPositionSalary>();

    [ForeignKey("JobTitleId")]
    [InverseProperty("JobPositions")]
    public virtual JobTitle JobTitle { get; set; }

    [ForeignKey("RankId")]
    [InverseProperty("JobPositions")]
    public virtual Rank Rank { get; set; }
}
