using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class RolesMenu
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Role")]
    public int RoleId { get; set; }

    [DisplayName("Menu")]
    public int MenuId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("MenuId")]
    [InverseProperty("RolesMenus")]
    public virtual Menu Menu { get; set; }

    [ForeignKey("RoleId")]
    [InverseProperty("RolesMenus")]
    public virtual Role Role { get; set; }
}
