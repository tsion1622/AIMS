using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StudentSemesterMark
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student Batch")]
    public int StudentBatchId { get; set; }

    [DisplayName("Semester")]
    public int SemesterId { get; set; }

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

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("AcademicStatusId")]
    [InverseProperty("StudentSemesterMarks")]
    public virtual AcademicStatus AcademicStatus { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("StudentSemesterMarks")]
    public virtual Employee ActionByNavigation { get; set; }

    [ForeignKey("SemesterId")]
    [InverseProperty("StudentSemesterMarks")]
    public virtual Semester Semester { get; set; }

    [ForeignKey("StudentBatchId")]
    [InverseProperty("StudentSemesterMarks")]
    public virtual StudentBatch StudentBatch { get; set; }
}
