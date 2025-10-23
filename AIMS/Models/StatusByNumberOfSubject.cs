using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StatusByNumberOfSubject
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Stream")]
    public int StreamId { get; set; }

    [DisplayName("Grade Leve")]
    public int GradeLeveId { get; set; }

    [DisplayName("Number Of Subjects")]
    public int NumberOfSubjects { get; set; }

    [DisplayName("Mark")]
    public double Mark { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("GradeLeveId")]
    [InverseProperty("StatusByNumberOfSubjects")]
    public virtual GradeLevel GradeLeve { get; set; }

    [ForeignKey("StreamId")]
    [InverseProperty("StatusByNumberOfSubjects")]
    public virtual Stream Stream { get; set; }
}
