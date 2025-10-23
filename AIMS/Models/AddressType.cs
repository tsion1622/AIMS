using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class AddressType
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Name As Display")]
    public bool NameAsDisplay { get; set; }

    [DisplayName("Order Number")]
    public int OrderNumber { get; set; }

    [DisplayName("Has Options")]
    public bool HasOptions { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Icon")]
    public string Icon { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("AddressType")]
    public virtual ICollection<AddressTypeOption> AddressTypeOptions { get; set; } = new List<AddressTypeOption>();

    [InverseProperty("AddressType")]
    public virtual ICollection<EmergencyContactAddress> EmergencyContactAddresses { get; set; } = new List<EmergencyContactAddress>();

    [InverseProperty("AddressType")]
    public virtual ICollection<EmployeeAddress> EmployeeAddresses { get; set; } = new List<EmployeeAddress>();

    [InverseProperty("AddressType")]
    public virtual ICollection<StudentAddress> StudentAddresses { get; set; } = new List<StudentAddress>();
}
