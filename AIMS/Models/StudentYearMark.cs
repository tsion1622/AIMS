using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StudentYearMark
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student Batch")]
    public int StudentBatchId { get; set; }

    [DisplayName("Total Mark")]
    public double TotalMark { get; set; }

    [DisplayName("Average")]
    public double Average { get; set; }

    [DisplayName("Rank Of Class")]
    public int RankOfClass { get; set; }

    [DisplayName("Rank Of Batch")]
    public int RankOfBatch { get; set; }

    [DisplayName("Academic Status")]
    public int AcademicStatusId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [ForeignKey("AcademicStatusId")]
    [InverseProperty("StudentYearMarks")]
    public virtual AcademicStatus AcademicStatus { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("StudentYearMarks")]
    public virtual Employee ActionByNavigation { get; set; }

    [ForeignKey("StudentBatchId")]
    [InverseProperty("StudentYearMarks")]
    public virtual StudentBatch StudentBatch { get; set; }
}
