using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class LeaveRequest
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [DisplayName("Leave Type")]
    public int LeaveTypeId { get; set; }

    [DisplayName("Reason")]
    public string Reason { get; set; }

    [Required]
    [StringLength(10)]
    [DisplayName("Fiscal Year")]
    public string FiscalYear { get; set; }

    [DisplayName("Number Of Days")]
    public int NumberOfDays { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Requested Date")]
    public DateTime RequestedDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("LeaveRequests")]
    public virtual Employee Employee { get; set; }

    [ForeignKey("LeaveTypeId")]
    [InverseProperty("LeaveRequests")]
    public virtual LeaveType LeaveType { get; set; }
}
