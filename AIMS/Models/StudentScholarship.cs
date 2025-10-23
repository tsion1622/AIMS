using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StudentScholarship
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student")]
    public int StudentId { get; set; }

    [DisplayName("Scholarship Type")]
    public int ScholarshipTypeId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ScholarshipTypeId")]
    [InverseProperty("StudentScholarships")]
    public virtual ScholarshipType ScholarshipType { get; set; }

    [ForeignKey("StudentId")]
    [InverseProperty("StudentScholarships")]
    public virtual Student Student { get; set; }

    [InverseProperty("StudentScholarship")]
    public virtual ICollection<StudentSponsor> StudentSponsors { get; set; } = new List<StudentSponsor>();
}
