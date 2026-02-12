using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class JobDescription
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Job Position")]
    public int JobPositionId { get; set; }

    [Required]
    [Column(TypeName = "ntext")]
    [DisplayName("Description")]
    public string Description { get; set; }

    [Column(TypeName = "ntext")]
    [DisplayName("Criteria")]
    public string Criteria { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("JobPositionId")]
    [InverseProperty("JobDescriptions")]
    public virtual JobPosition JobPosition { get; set; }
}
