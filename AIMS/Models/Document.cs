using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Document
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Category")]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(150)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Description")]
    public string Description { get; set; }

    [DisplayName("Shelf Slot")]
    public int? ShelfSlotId { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Uploaded Date")]
    public DateTime UploadedDate { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("Documents")]
    public virtual Employee ActionByNavigation { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Documents")]
    public virtual DocumentCategory Category { get; set; }

    [InverseProperty("Document")]
    public virtual ICollection<DocumentFile> DocumentFiles { get; set; } = new List<DocumentFile>();

    [InverseProperty("Document")]
    public virtual ICollection<EmployeeDocument> EmployeeDocuments { get; set; } = new List<EmployeeDocument>();

    [ForeignKey("ShelfSlotId")]
    [InverseProperty("Documents")]
    public virtual ShelfSlot ShelfSlot { get; set; }

    [InverseProperty("Document")]
    public virtual ICollection<StudentDocument> StudentDocuments { get; set; } = new List<StudentDocument>();
}
