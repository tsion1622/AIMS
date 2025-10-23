using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Store
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [DisplayName("Branch")]
    public int BranchId { get; set; }

    [DisplayName("Store Type")]
    public int StoreTypeId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("BranchId")]
    [InverseProperty("Stores")]
    public virtual Branch Branch { get; set; }

    [InverseProperty("Store")]
    public virtual ICollection<Shelf> Shelves { get; set; } = new List<Shelf>();

    [InverseProperty("Stoke")]
    public virtual ICollection<StoreAllocation> StoreAllocations { get; set; } = new List<StoreAllocation>();

    [ForeignKey("StoreTypeId")]
    [InverseProperty("Stores")]
    public virtual StoreType StoreType { get; set; }
}
