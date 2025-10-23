using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class DocumentFile
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Document")]
    public int DocumentId { get; set; }

    [Column("FileURL")]
    [DisplayName("File Url")]
    public string FileUrl { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("DocumentId")]
    [InverseProperty("DocumentFiles")]
    public virtual Document Document { get; set; }
}
