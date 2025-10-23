using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StudentPayment
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student Batch")]
    public int StudentBatchId { get; set; }

    [DisplayName("Amount")]
    public double Amount { get; set; }

    [DisplayName("Payment Mode")]
    public int PaymentModeId { get; set; }

    [DisplayName("Bank Account")]
    public int? BankAccountId { get; set; }

    [StringLength(50)]
    [DisplayName("Transaction Reference Number")]
    public string TransactionReferenceNumber { get; set; }

    [StringLength(150)]
    [DisplayName("Attachement")]
    public string Attachement { get; set; }

    [StringLength(250)]
    [DisplayName("Remark")]
    public string Remark { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Payment Date")]
    public DateTime PaymentDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("StudentPayments")]
    public virtual Employee ActionByNavigation { get; set; }

    [ForeignKey("BankAccountId")]
    [InverseProperty("StudentPayments")]
    public virtual BankAccount BankAccount { get; set; }

    [ForeignKey("PaymentModeId")]
    [InverseProperty("StudentPayments")]
    public virtual PaymentMode PaymentMode { get; set; }

    [InverseProperty("StudentPayment")]
    public virtual ICollection<RequiredFeePayment> RequiredFeePayments { get; set; } = new List<RequiredFeePayment>();

    [ForeignKey("StudentBatchId")]
    [InverseProperty("StudentPayments")]
    public virtual StudentBatch StudentBatch { get; set; }

    [InverseProperty("StudentPament")]
    public virtual ICollection<StudentPaymentApproval> StudentPaymentApprovals { get; set; } = new List<StudentPaymentApproval>();
}
