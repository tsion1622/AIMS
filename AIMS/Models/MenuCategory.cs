using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

[Table("MenuCategory")]
public partial class MenuCategory
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [StringLength(50)]
    [DisplayName("Icon")]
    public string Icon { get; set; }

    [DisplayName("Parent")]
    public int? ParentId { get; set; }

    [DisplayName("Application")]
    public int ApplicationId { get; set; }

    [DisplayName("Menu Type")]
    public int MenuTypeId { get; set; }

    [DisplayName("Order Number")]
    public int? OrderNumber { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ApplicationId")]
    [InverseProperty("MenuCategories")]
    public virtual Application Application { get; set; }

    [InverseProperty("Parent")]
    public virtual ICollection<MenuCategory> InverseParent { get; set; } = new List<MenuCategory>();

    [ForeignKey("MenuTypeId")]
    [InverseProperty("MenuCategories")]
    public virtual MenuType MenuType { get; set; }

    [InverseProperty("MenuCategory")]
    public virtual ICollection<Menu> Menus { get; set; } = new List<Menu>();

    [ForeignKey("ParentId")]
    [InverseProperty("InverseParent")]
    public virtual MenuCategory Parent { get; set; }
}
