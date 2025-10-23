using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Relationship
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("Relationship")]
    public virtual ICollection<EmployeeDependant> EmployeeDependants { get; set; } = new List<EmployeeDependant>();

    [InverseProperty("Relationship")]
    public virtual ICollection<EmployeeEmergencyContact> EmployeeEmergencyContacts { get; set; } = new List<EmployeeEmergencyContact>();
}
