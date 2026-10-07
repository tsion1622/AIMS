using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StudentAccount
{
    [DisplayName("Id")]
    public int Id { get; set; }

    [Key]
    [DisplayName("Student")]
    public int StudentId { get; set; }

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

    [Column(TypeName = "datetime")]
    [DisplayName("Created Date")]
    public DateTime CreatedDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("StudentId")]
    public virtual Student Student { get; set; }
}
