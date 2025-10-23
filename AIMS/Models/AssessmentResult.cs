using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class AssessmentResult
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Assessment")]
    public int AssessmentId { get; set; }

    [DisplayName("Student Batch")]
    public int StudentBatchId { get; set; }

    [DisplayName("Score")]
    public double? Score { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("AssessmentId")]
    [InverseProperty("AssessmentResults")]
    public virtual Assessment Assessment { get; set; }

    [ForeignKey("StudentBatchId")]
    [InverseProperty("AssessmentResults")]
    public virtual StudentBatch StudentBatch { get; set; }
}
