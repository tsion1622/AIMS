using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class UserLogon
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("User")]
    public int UserId { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Finger Print")]
    public string FingerPrint { get; set; }

    [Required]
    [StringLength(250)]
    [DisplayName("User Agent")]
    public string UserAgent { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Platform")]
    public string Platform { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Browser")]
    public string Browser { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Time Zone")]
    public string TimeZone { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Log Date")]
    public DateTime LogDate { get; set; }

    [Required]
    [StringLength(8)]
    [DisplayName("Verification Code")]
    public string VerificationCode { get; set; }

    [DisplayName("Is Verified")]
    public bool IsVerified { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserLogons")]
    public virtual User User { get; set; }
}
