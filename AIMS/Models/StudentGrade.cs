using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

[Table("StudentGrade")]
public partial class StudentGrade
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student Batch")]
    public int StudentBatchId { get; set; }

    [DisplayName("Subject")]
    public int SubjectId { get; set; }

    [DisplayName("Semester")]
    public int SemesterId { get; set; }

    [DisplayName("Mark")]
    public double Mark { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Created Date")]
    public DateTime CreatedDate { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("StudentGrades")]
    public virtual Employee ActionByNavigation { get; set; }

    [ForeignKey("SemesterId")]
    [InverseProperty("StudentGrades")]
    public virtual Semester Semester { get; set; }

    [ForeignKey("StudentBatchId")]
    [InverseProperty("StudentGrades")]
    public virtual StudentBatch StudentBatch { get; set; }

    [ForeignKey("SubjectId")]
    [InverseProperty("StudentGrades")]
    public virtual Subject Subject { get; set; }
}
