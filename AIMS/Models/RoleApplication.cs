using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

[Keyless]
public partial class RoleApplication
{
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [StringLength(50)]
    [DisplayName("Icon")]
    public string Icon { get; set; }

    [StringLength(50)]
    [DisplayName("Code")]
    public string Code { get; set; }

    [StringLength(10)]
    [DisplayName("Version")]
    public string Version { get; set; }

    [DisplayName("Description")]
    public string Description { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [DisplayName("Role")]
    public int RoleId { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Role Name")]
    public string RoleName { get; set; }
}
