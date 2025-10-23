using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Subject
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Stream")]
    public int StreamId { get; set; }

    [DisplayName("Grade Level")]
    public int GradeLevelId { get; set; }

    [DisplayName("Category")]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(100)]
    [DisplayName("Name")]
    public string Name { get; set; }

    [StringLength(10)]
    [DisplayName("Code")]
    public string Code { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Subjects")]
    public virtual SubjectCategory Category { get; set; }

    [ForeignKey("GradeLevelId")]
    [InverseProperty("Subjects")]
    public virtual GradeLevel GradeLevel { get; set; }

    [InverseProperty("Subject")]
    public virtual ICollection<InstructorAllocation> InstructorAllocations { get; set; } = new List<InstructorAllocation>();

    [InverseProperty("Subject")]
    public virtual ICollection<StatusBySubject> StatusBySubjects { get; set; } = new List<StatusBySubject>();

    [ForeignKey("StreamId")]
    [InverseProperty("Subjects")]
    public virtual Stream Stream { get; set; }

    [InverseProperty("Subject")]
    public virtual ICollection<StudentGrade> StudentGrades { get; set; } = new List<StudentGrade>();
}
