using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Department
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Parent")]
    public int? ParentId { get; set; }

    [DisplayName("Department Category")]
    public int DepartmentCategoryId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("Department")]
    public virtual ICollection<BranchDepartment> BranchDepartments { get; set; } = new List<BranchDepartment>();

    [ForeignKey("DepartmentCategoryId")]
    [InverseProperty("Departments")]
    public virtual DepartmentCategory DepartmentCategory { get; set; }

    [InverseProperty("Parent")]
    public virtual ICollection<Department> InverseParent { get; set; } = new List<Department>();

    [ForeignKey("ParentId")]
    [InverseProperty("InverseParent")]
    public virtual Department Parent { get; set; }
}
