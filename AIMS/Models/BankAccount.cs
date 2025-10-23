using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class BankAccount
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Bank")]
    public int BankId { get; set; }

    [StringLength(50)]
    [DisplayName("Branch")]
    public string Branch { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Account Number")]
    public string AccountNumber { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("BankAccounts")]
    public virtual Bank Bank { get; set; }

    [InverseProperty("BankAccount")]
    public virtual ICollection<StudentPayment> StudentPayments { get; set; } = new List<StudentPayment>();
}
