using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class FeeTypeDetail
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Fee Type")]
    public int FeeTypeId { get; set; }

    [DisplayName("Unit Price")]
    public double UnitPrice { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("From Date")]
    public DateTime FromDate { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("To Date")]
    public DateTime? ToDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("FeeTypeId")]
    [InverseProperty("FeeTypeDetails")]
    public virtual FeeType FeeType { get; set; }
}
