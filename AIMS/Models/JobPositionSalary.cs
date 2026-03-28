using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class JobPositionSalary
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Job Position")]
    public int JobPositionId { get; set; }

    [DisplayName("Salary Scale")]
    public int SalaryScaleId { get; set; }

    [DisplayName("Salary")]
    public double Salary { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("From Date")]
    public string FromDate { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("To Date")]
    public string ToDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("JobPositionSalar")]
    public virtual ICollection<EmployeeJobPositionSalary> EmployeeJobPositionSalaries { get; set; } = new List<EmployeeJobPositionSalary>();

    [ForeignKey("JobPositionId")]
    [InverseProperty("JobPositionSalaries")]
    public virtual JobPosition JobPosition { get; set; }

    [ForeignKey("SalaryScaleId")]
    [InverseProperty("JobPositionSalaries")]
    public virtual SalaryScale SalaryScale { get; set; }

    //public static implicit operator JobPositionSalary(JobPositionSalary v)
    //{
    //    throw new NotImplementedException();
    //}
}
