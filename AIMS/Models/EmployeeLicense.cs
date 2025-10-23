using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeLicense
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [DisplayName("License")]
    public int LicenseId { get; set; }

    [Required]
    [StringLength(25)]
    [DisplayName("License Number")]
    public string LicenseNumber { get; set; }

    [DisplayName("Issued Date")]
    public DateOnly IssuedDate { get; set; }

    [DisplayName("Expiry Date")]
    public DateOnly? ExpiryDate { get; set; }

    [DisplayName("Memo")]
    public string Memo { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeLicenses")]
    public virtual Employee Employee { get; set; }

    [ForeignKey("LicenseId")]
    [InverseProperty("EmployeeLicenses")]
    public virtual License License { get; set; }
}
