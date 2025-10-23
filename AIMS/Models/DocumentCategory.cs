using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class DocumentCategory
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Document Type")]
    public int DocumentTypeId { get; set; }

    [DisplayName("Branch Department")]
    public int BranchDepartmentId { get; set; }

    [Required]
    [StringLength(250)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Created Date")]
    public DateOnly CreatedDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("DocumentTypeId")]
    [InverseProperty("DocumentCategories")]
    public virtual DocumentType DocumentType { get; set; }

    [InverseProperty("Category")]
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
}
