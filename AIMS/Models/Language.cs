using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Language
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(25)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [StringLength(10)]
    [DisplayName("Langudge Code")]
    public string LangudgeCode { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("Language")]
    public virtual ICollection<EmployeeLanguageSkill> EmployeeLanguageSkills { get; set; } = new List<EmployeeLanguageSkill>();

    [InverseProperty("DefaultLanguage")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
