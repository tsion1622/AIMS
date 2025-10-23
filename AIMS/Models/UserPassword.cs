using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class UserPassword
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("User")]
    public int UserId { get; set; }

    [Required]
    [StringLength(150)]
    [DisplayName("Password")]
    public string Password { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Changed Date")]
    public DateTime ChangedDate { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserPasswords")]
    public virtual User User { get; set; }
}
