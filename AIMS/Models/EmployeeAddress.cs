using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeAddress
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [DisplayName("Address Type")]
    public int AddressTypeId { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Value")]
    public string Value { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("AddressTypeId")]
    [InverseProperty("EmployeeAddresses")]
    public virtual AddressType AddressType { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeAddresses")]
    public virtual Employee Employee { get; set; }
}
