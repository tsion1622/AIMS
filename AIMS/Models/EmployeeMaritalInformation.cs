using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeMaritalInformation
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

    [DisplayName("Date From")]
    public DateOnly DateFrom { get; set; }

    [DisplayName("Date To")]
    public DateOnly? DateTo { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeMaritalInformations")]
    public virtual Employee Employee { get; set; }
}
