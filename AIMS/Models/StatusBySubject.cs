using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StatusBySubject
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Stream")]
    public int StreamId { get; set; }

    [DisplayName("Grade Level")]
    public int GradeLevelId { get; set; }

    [DisplayName("Subject")]
    public int SubjectId { get; set; }

    [DisplayName("Mark")]
    public double Mark { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("GradeLevelId")]
    [InverseProperty("StatusBySubjects")]
    public virtual GradeLevel GradeLevel { get; set; }

    [ForeignKey("StreamId")]
    [InverseProperty("StatusBySubjects")]
    public virtual Stream Stream { get; set; }

    [ForeignKey("SubjectId")]
    [InverseProperty("StatusBySubjects")]
    public virtual Subject Subject { get; set; }
}
