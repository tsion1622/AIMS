using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Application
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [StringLength(20)]
    [DisplayName("Acronym")]
    public string Acronym { get; set; }

    [StringLength(50)]
    [DisplayName("Icon")]
    public string Icon { get; set; }

    [StringLength(50)]
    [DisplayName("Code")]
    public string Code { get; set; }

    [StringLength(20)]
    [DisplayName("Color")]
    public string Color { get; set; }

    [StringLength(10)]
    [DisplayName("Version")]
    public string Version { get; set; }

    [DisplayName("Description")]
    public string Description { get; set; }

    [Column("URL")]
    [StringLength(100)]
    [DisplayName("Url")]
    public string Url { get; set; }

    [DisplayName("Order Number")]
    public int? OrderNumber { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("Application")]
    public virtual ICollection<MenuCategory> MenuCategories { get; set; } = new List<MenuCategory>();
}
