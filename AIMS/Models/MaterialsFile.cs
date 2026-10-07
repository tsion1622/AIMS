using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

[Index("CreatedBy", Name = "IX_MaterialsFiles_CreatedBy")]
[Index("CreatedDate", Name = "IX_MaterialsFiles_CreatedDate")]
[Index("FileHash", Name = "IX_MaterialsFiles_FileHash")]
[Index("FileTypeId", Name = "IX_MaterialsFiles_FileTypeId")]
[Index("IsActive", Name = "IX_MaterialsFiles_IsActive")]
[Index("IsDeleted", Name = "IX_MaterialsFiles_IsDeleted")]
[Index("MaterialId", Name = "IX_MaterialsFiles_MaterialId")]
public partial class MaterialsFile
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(255)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Material")]
    public int MaterialId { get; set; }

    [Required]
    [StringLength(500)]
    [DisplayName("Url")]
    public string Url { get; set; }

    [DisplayName("File Type")]
    public int FileTypeId { get; set; }

    [DisplayName("Size")]
    public long Size { get; set; }

    [Required]
    [StringLength(255)]
    [DisplayName("File Hash")]
    public string FileHash { get; set; }

    [DisplayName("Created Date")]
    public DateTime CreatedDate { get; set; }

    [DisplayName("Created By")]
    public int CreatedBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("FileTypeId")]
    [InverseProperty("MaterialsFiles")]
    public virtual FileType FileType { get; set; }

    [ForeignKey("MaterialId")]
    [InverseProperty("MaterialsFiles")]
    public virtual Material Material { get; set; }
}
