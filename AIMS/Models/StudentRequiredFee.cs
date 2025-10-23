using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StudentRequiredFee
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student Batch")]
    public int StudentBatchId { get; set; }

    [DisplayName("Fee Type")]
    public int FeeTypeId { get; set; }

    [DisplayName("Quantity")]
    public double Quantity { get; set; }

    [DisplayName("Unit Price")]
    public double UnitPrice { get; set; }

    [DisplayName("Total Payment")]
    public double TotalPayment { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Ordered Date")]
    public DateTime OrderedDate { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Due Date")]
    public DateTime? DueDate { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("StudentRequiredFees")]
    public virtual Employee ActionByNavigation { get; set; }

    [InverseProperty("RequiredFee")]
    public virtual ICollection<RequiredFeePayment> RequiredFeePayments { get; set; } = new List<RequiredFeePayment>();

    [ForeignKey("StudentBatchId")]
    [InverseProperty("StudentRequiredFees")]
    public virtual StudentBatch StudentBatch { get; set; }
}
