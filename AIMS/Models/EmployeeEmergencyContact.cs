using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeEmergencyContact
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
    [DisplayName("Middle Name")]
    public string MiddleName { get; set; }

    [Required]
    [StringLength(15)]
    [DisplayName("Last Name")]
    public string LastName { get; set; }

    [DisplayName("Sex")]
    public int SexId { get; set; }

    [DisplayName("Relationship")]
    public int RelationshipId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("EmergencyContact")]
    public virtual ICollection<EmergencyContactAddress> EmergencyContactAddresses { get; set; } = new List<EmergencyContactAddress>();

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeEmergencyContacts")]
    public virtual Employee Employee { get; set; }

    [ForeignKey("RelationshipId")]
    [InverseProperty("EmployeeEmergencyContacts")]
    public virtual Relationship Relationship { get; set; }

    [ForeignKey("SexId")]
    [InverseProperty("EmployeeEmergencyContacts")]
    public virtual Sex Sex { get; set; }
}
