using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeSkill
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [DisplayName("Skill")]
    public int SkillId { get; set; }

    [DisplayName("Years Of Experiences")]
    public double YearsOfExperiences { get; set; }

    [Required]
    [DisplayName("Memo")]
    public string Memo { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeSkills")]
    public virtual Employee Employee { get; set; }

    [ForeignKey("SkillId")]
    [InverseProperty("EmployeeSkills")]
    public virtual Skill Skill { get; set; }
}
