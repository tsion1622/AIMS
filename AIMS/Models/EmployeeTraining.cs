using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class EmployeeTraining
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Employee")]
    public int EmployeeId { get; set; }

    [DisplayName("Training")]
    public int TrainingId { get; set; }

    [DisplayName("From Date")]
    public DateOnly FromDate { get; set; }

    [DisplayName("To Date")]
    public DateOnly ToDate { get; set; }

    [DisplayName("Number Of Days")]
    public int NumberOfDays { get; set; }

    [DisplayName("Is Certified")]
    public bool IsCertified { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeTrainings")]
    public virtual Employee Employee { get; set; }

    [ForeignKey("TrainingId")]
    [InverseProperty("EmployeeTrainings")]
    public virtual Training Training { get; set; }
}
