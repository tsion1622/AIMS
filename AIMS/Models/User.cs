using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class User
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [StringLength(100)]
    [DisplayName("Email")]
    public string Email { get; set; }

    [Required]
    [StringLength(20)]
    [DisplayName("Mobile Number")]
    public string MobileNumber { get; set; }

    [StringLength(20)]
    [DisplayName("Telegram")]
    public string TelegramId { get; set; }

    [Required]
    [StringLength(100)]
    [DisplayName("User Name")]
    public string UserName { get; set; }

    [Required]
    [StringLength(150)]
    [DisplayName("Password")]
    public string Password { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Last Logon")]
    public DateTime? LastLogon { get; set; }

    [DisplayName("Failure Count")]
    public int? FailureCount { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Block End Date")]
    public DateTime? BlockEndDate { get; set; }

    [DisplayName("Default Language")]
    public int? DefaultLanguageId { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Created Date")]
    public DateTime CreatedDate { get; set; }

    [StringLength(350)]
    [DisplayName("Photo")]
    public string Photo { get; set; }

    [Column("Use2FA")]
    [DisplayName("Use2 Fa")]
    public bool Use2Fa { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("DefaultLanguageId")]
    [InverseProperty("Users")]
    public virtual Language DefaultLanguage { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("Users")]
    public virtual Employee Employee { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<UserEmail> UserEmails { get; set; } = new List<UserEmail>();

    [InverseProperty("User")]
    public virtual ICollection<UserLogon> UserLogons { get; set; } = new List<UserLogon>();

    [InverseProperty("User")]
    public virtual ICollection<UserPasswordReset> UserPasswordResets { get; set; } = new List<UserPasswordReset>();

    [InverseProperty("User")]
    public virtual ICollection<UserPassword> UserPasswords { get; set; } = new List<UserPassword>();

    [InverseProperty("User")]
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
