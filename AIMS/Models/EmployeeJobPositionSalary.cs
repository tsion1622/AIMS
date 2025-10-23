using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeJobPositionSalary
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [DisplayName("Job Position Salar")]
    public int JobPositionSalarId { get; set; }

    [DisplayName("Position")]
    public int PositionId { get; set; }

    [DisplayName("Employement Type")]
    public int EmployementTypeId { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Employed Date")]
    public string EmployedDate { get; set; }

    [StringLength(50)]
    [DisplayName("End Date")]
    public string EndDate { get; set; }

    [StringLength(15)]
    [DisplayName("Position Number")]
    public string PositionNumber { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeJobPositionSalaries")]
    public virtual Employee Employee { get; set; }

    [InverseProperty("EmployeeJobPositionSalary")]
    public virtual ICollection<EmployeeSalaryIncrement> EmployeeSalaryIncrements { get; set; } = new List<EmployeeSalaryIncrement>();

    [ForeignKey("EmployementTypeId")]
    [InverseProperty("EmployeeJobPositionSalaries")]
    public virtual EmployementType EmployementType { get; set; }

    [ForeignKey("JobPositionSalarId")]
    [InverseProperty("EmployeeJobPositionSalaries")]
    public virtual JobPositionSalary JobPositionSalar { get; set; }

    [ForeignKey("PositionId")]
    [InverseProperty("EmployeeJobPositionSalaries")]
    public virtual Position Position { get; set; }
}
