using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class ShelfSlot
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Shelf")]
    public int ShelfId { get; set; }

    [DisplayName("Row Number")]
    public int RowNumber { get; set; }

    [Required]
    [StringLength(10)]
    [DisplayName("Slot")]
    public string Slot { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("ShelfSlot")]
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    [ForeignKey("ShelfId")]
    [InverseProperty("ShelfSlots")]
    public virtual Shelf Shelf { get; set; }
}
