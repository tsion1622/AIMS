using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Student
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [StringLength(15)]
    [DisplayName("Id Number")]
    public string IdNumber { get; set; }

    [Required]
    [StringLength(25)]
    [DisplayName("First Name")]
    public string FirstName { get; set; }

    [Required]
    [StringLength(25)]
    [DisplayName("Middle Name")]
    public string MiddleName { get; set; }

    [StringLength(25)]
    [DisplayName("Last Name")]
    public string LastName { get; set; }

    [DisplayName("Sex")]
    public int SexId { get; set; }

    [StringLength(30)]
    [DisplayName("Date Of Birth")]
    public string DateOfBirth { get; set; }

    [DisplayName("Nationality")]
    public int NationalityId { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Created Date")]
    public DateOnly CreatedDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("Students")]
    public virtual Employee ActionByNavigation { get; set; }

    [ForeignKey("NationalityId")]
    [InverseProperty("Students")]
    public virtual Country Nationality { get; set; }

    [ForeignKey("SexId")]
    [InverseProperty("Students")]
    public virtual Sex Sex { get; set; }

    [InverseProperty("Student")]
    public virtual ICollection<StudentAddress> StudentAddresses { get; set; } = new List<StudentAddress>();

    [InverseProperty("Student")]
    public virtual ICollection<StudentBatch> StudentBatches { get; set; } = new List<StudentBatch>();

    [InverseProperty("Student")]
    public virtual ICollection<StudentDocument> StudentDocuments { get; set; } = new List<StudentDocument>();

    [InverseProperty("Student")]
    public virtual ICollection<StudentImage> StudentImages { get; set; } = new List<StudentImage>();

    [InverseProperty("Student")]
    public virtual ICollection<StudentScholarship> StudentScholarships { get; set; } = new List<StudentScholarship>();
}
