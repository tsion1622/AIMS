using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeDependant
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [Required]
    [StringLength(15)]
    [DisplayName("First Name")]
    public string FirstName { get; set; }

    [Required]
    [StringLength(15)]
    [DisplayName("Father Name")]
    public string FatherName { get; set; }

    [Required]
    [StringLength(15)]
    [DisplayName("Last Name")]
    public string LastName { get; set; }

    [DisplayName("Sex")]
    public int SexId { get; set; }

    [DisplayName("Date Of Birth")]
    public DateOnly DateOfBirth { get; set; }

    [DisplayName("Relationship")]
    public int RelationshipId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeDependants")]
    public virtual Employee Employee { get; set; }

    [ForeignKey("RelationshipId")]
    [InverseProperty("EmployeeDependants")]
    public virtual Relationship Relationship { get; set; }

    [ForeignKey("SexId")]
    [InverseProperty("EmployeeDependants")]
    public virtual Sex Sex { get; set; }
}
