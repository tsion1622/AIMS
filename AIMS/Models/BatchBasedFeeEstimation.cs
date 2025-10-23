using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class BatchBasedFeeEstimation
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Batch")]
    public int BatchId { get; set; }

    [DisplayName("Fee Type")]
    public int FeeTypeId { get; set; }

    [DisplayName("Unit Price")]
    public double UnitPrice { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("BatchId")]
    [InverseProperty("BatchBasedFeeEstimations")]
    public virtual Batch Batch { get; set; }

    [ForeignKey("FeeTypeId")]
    [InverseProperty("BatchBasedFeeEstimations")]
    public virtual FeeType FeeType { get; set; }
}
