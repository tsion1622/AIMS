using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeSalaryIncrement
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee Job Position Salary")]
    public int EmployeeJobPositionSalaryId { get; set; }

    [DisplayName("Amount")]
    public double Amount { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Planted Date")]
    public DateTime PlantedDate { get; set; }

    [DisplayName("Salary Planting Reason")]
    public int SalaryPlantingReasonId { get; set; }

    [DisplayName("Is Deductible")]
    public bool IsDeductible { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("EmployeeSalaryIncrements")]
    public virtual Employee ActionByNavigation { get; set; }

    [ForeignKey("EmployeeJobPositionSalaryId")]
    [InverseProperty("EmployeeSalaryIncrements")]
    public virtual EmployeeJobPositionSalary EmployeeJobPositionSalary { get; set; }

    [ForeignKey("SalaryPlantingReasonId")]
    [InverseProperty("EmployeeSalaryIncrements")]
    public virtual SalaryIncrementReason SalaryPlantingReason { get; set; }
}
