using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class FeeType
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [StringLength(15)]
    [DisplayName("Measurement Unit")]
    public string MeasurementUnit { get; set; }

    [DisplayName("Is Per Credit Hour")]
    public bool IsPerCreditHour { get; set; }

    [DisplayName("Is Monthly")]
    public bool IsMonthly { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("FeeType")]
    public virtual ICollection<BatchBasedFeeEstimation> BatchBasedFeeEstimations { get; set; } = new List<BatchBasedFeeEstimation>();

    [InverseProperty("FeeType")]
    public virtual ICollection<FeeTypeDetail> FeeTypeDetails { get; set; } = new List<FeeTypeDetail>();
}
