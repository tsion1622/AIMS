using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StatusByMark
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Stream")]
    public int StreamId { get; set; }

    [DisplayName("Grade Level")]
    public int GradeLevelId { get; set; }

    [DisplayName("Total Mark")]
    public double TotalMark { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("GradeLevelId")]
    [InverseProperty("StatusByMarks")]
    public virtual GradeLevel GradeLevel { get; set; }

    [ForeignKey("StreamId")]
    [InverseProperty("StatusByMarks")]
    public virtual Stream Stream { get; set; }
}
