using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Menu
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Menu Category")]
    public int MenuCategoryId { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Title")]
    public string Title { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Controller")]
    public string Controller { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Action")]
    public string Action { get; set; }

    [DisplayName("Is Menu")]
    public bool IsMenu { get; set; }

    [DisplayName("Order Number")]
    public int? OrderNumber { get; set; }

    [DisplayName("Is Traceable")]
    public bool IsTraceable { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("MenuCategoryId")]
    [InverseProperty("Menus")]
    public virtual MenuCategory MenuCategory { get; set; }

    [InverseProperty("Menu")]
    public virtual ICollection<RolesMenu> RolesMenus { get; set; } = new List<RolesMenu>();
}
