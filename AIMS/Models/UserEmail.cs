using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class UserEmail
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("User")]
    public int UserId { get; set; }

    [Required]
    [StringLength(150)]
    [DisplayName("Email")]
    public string Email { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserEmails")]
    public virtual User User { get; set; }
}
