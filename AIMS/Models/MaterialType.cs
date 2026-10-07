using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

[Index("IsActive", Name = "IX_MaterialTypes_IsActive")]
[Index("IsDeleted", Name = "IX_MaterialTypes_IsDeleted")]
public partial class MaterialType
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [StringLength(255)]
    [DisplayName("Description")]
    public string Description { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("MaterialType")]
    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
