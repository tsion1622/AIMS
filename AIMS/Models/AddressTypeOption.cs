using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class AddressTypeOption
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Address Type")]
    public int AddressTypeId { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("AddressTypeId")]
    [InverseProperty("AddressTypeOptions")]
    public virtual AddressType AddressType { get; set; }
}
