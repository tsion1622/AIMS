using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Shelf
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Store")]
    public int StoreId { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Shelf Number")]
    public string ShelfNumber { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("Shelf")]
    public virtual ICollection<ShelfSlot> ShelfSlots { get; set; } = new List<ShelfSlot>();

    [ForeignKey("StoreId")]
    [InverseProperty("Shelves")]
    public virtual Store Store { get; set; }
}
