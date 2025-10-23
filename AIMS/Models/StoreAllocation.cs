using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StoreAllocation
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [DisplayName("Stoke")]
    public int StokeId { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("From Date")]
    public DateTime FromDate { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("To Date")]
    public DateTime ToDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("StoreAllocations")]
    public virtual Employee Employee { get; set; }

    [ForeignKey("StokeId")]
    [InverseProperty("StoreAllocations")]
    public virtual Store Stoke { get; set; }
}
