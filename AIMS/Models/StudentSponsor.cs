using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StudentSponsor
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Sponsor")]
    public int SponsorId { get; set; }

    [DisplayName("Student Scholarship")]
    public int StudentScholarshipId { get; set; }

    [StringLength(50)]
    [DisplayName("Attachment")]
    public string Attachment { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("SponsorId")]
    [InverseProperty("StudentSponsors")]
    public virtual Sponsor Sponsor { get; set; }

    [ForeignKey("StudentScholarshipId")]
    [InverseProperty("StudentSponsors")]
    public virtual StudentScholarship StudentScholarship { get; set; }
}
