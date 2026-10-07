using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

[Index("ActionBy", Name = "IX_StudentMessages_ActionBy")]
[Index("CreatedDate", Name = "IX_StudentMessages_CreatedDate")]
[Index("IsActive", Name = "IX_StudentMessages_IsActive")]
[Index("IsDeleted", Name = "IX_StudentMessages_IsDeleted")]
[Index("StudentId", Name = "IX_StudentMessages_StudentId")]
public partial class StudentMessage
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student")]
    public int StudentId { get; set; }

    [Required]
    [StringLength(200)]
    [DisplayName("Subject")]
    public string Subject { get; set; }

    [Required]
    [DisplayName("Message")]
    public string Message { get; set; }

    [DisplayName("Created Date")]
    public DateTime CreatedDate { get; set; }

    [DisplayName("Action By")]
    public int? ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }
}
