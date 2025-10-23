using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StudentImage
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student")]
    public int StudentId { get; set; }

    [Required]
    [StringLength(150)]
    [DisplayName("Image Url")]
    public string ImageUrl { get; set; }

    [DisplayName("Is Profile Image")]
    public bool IsProfileImage { get; set; }

    [DisplayName("Is Background Image")]
    public bool IsBackgroundImage { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("StudentId")]
    [InverseProperty("StudentImages")]
    public virtual Student Student { get; set; }
}
