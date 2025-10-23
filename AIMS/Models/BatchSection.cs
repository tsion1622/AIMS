using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class BatchSection
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Batch")]
    public int BatchId { get; set; }

    [Required]
    [StringLength(10)]
    [DisplayName("Section")]
    public string Section { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("BatchId")]
    [InverseProperty("BatchSections")]
    public virtual Batch Batch { get; set; }

    [InverseProperty("Section")]
    public virtual ICollection<InstructorAllocation> InstructorAllocations { get; set; } = new List<InstructorAllocation>();

    [InverseProperty("Section")]
    public virtual ICollection<StudentBatch> StudentBatches { get; set; } = new List<StudentBatch>();
}
