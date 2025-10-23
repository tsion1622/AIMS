using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class UserPasswordReset
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("User")]
    public int UserId { get; set; }

    [Required]
    [StringLength(100)]
    [DisplayName("Token")]
    public string Token { get; set; }

    [Required]
    [StringLength(12)]
    [DisplayName("Verification Code")]
    public string VerificationCode { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Expiry Date")]
    public DateTime ExpiryDate { get; set; }

    [DisplayName("Validated")]
    public bool Validated { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserPasswordResets")]
    public virtual User User { get; set; }
}
