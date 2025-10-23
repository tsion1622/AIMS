using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class RequiredFeePayment
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Required Fee")]
    public int RequiredFeeId { get; set; }

    [DisplayName("Student Payment")]
    public int StudentPaymentId { get; set; }

    [DisplayName("Amount")]
    public double Amount { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("RequiredFeeId")]
    [InverseProperty("RequiredFeePayments")]
    public virtual StudentRequiredFee RequiredFee { get; set; }

    [ForeignKey("StudentPaymentId")]
    [InverseProperty("RequiredFeePayments")]
    public virtual StudentPayment StudentPayment { get; set; }
}
