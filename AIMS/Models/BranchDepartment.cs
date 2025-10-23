using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class BranchDepartment
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Branch")]
    public int BranchId { get; set; }

    [DisplayName("Department")]
    public int DepartmentId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("BranchId")]
    [InverseProperty("BranchDepartments")]
    public virtual Branch Branch { get; set; }

    [ForeignKey("DepartmentId")]
    [InverseProperty("BranchDepartments")]
    public virtual Department Department { get; set; }

    [InverseProperty("BranchDepartment")]
    public virtual ICollection<JobPosition> JobPositions { get; set; } = new List<JobPosition>();
}
