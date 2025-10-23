using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class HomeRoomTeacher
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Batch")]
    public int BatchId { get; set; }

    [Required]
    [StringLength(10)]
    [DisplayName("Section")]
    public string Section { get; set; }

    [DisplayName("User")]
    public int UserId { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("BatchId")]
    [InverseProperty("HomeRoomTeachers")]
    public virtual Batch Batch { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("HomeRoomTeachers")]
    public virtual Employee User { get; set; }
}
