using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

[Index("CreatedDate", Name = "IX_Materials_CreatedDate")]
[Index("IsActive", Name = "IX_Materials_IsActive")]
[Index("IsDeleted", Name = "IX_Materials_IsDeleted")]
[Index("MaterialTypeId", Name = "IX_Materials_MaterialTypeId")]
[Index("SubjectId", Name = "IX_Materials_SubjectId")]
[Index("UserId", Name = "IX_Materials_UserId")]
public partial class Material
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    [DisplayName("Title")]
    public string Title { get; set; }

    [DisplayName("Description")]
    public string Description { get; set; }

    [DisplayName("Subject")]
    public int SubjectId { get; set; }

    [DisplayName("Material Type")]
    public int MaterialTypeId { get; set; }

    [DisplayName("User")]
    public int UserId { get; set; }

    [DisplayName("Created Date")]
    public DateTime CreatedDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("MaterialTypeId")]
    [InverseProperty("Materials")]
    public virtual MaterialType MaterialType { get; set; }

    [InverseProperty("Material")]
    public virtual ICollection<MaterialsFile> MaterialsFiles { get; set; } = new List<MaterialsFile>();
}
