using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIMS.Models;

public partial class ClassSchedule
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Batch")]
    public int BatchId { get; set; }

    [DisplayName("Section")]
    public int SectionId { get; set; }

    [DisplayName("Semester")]
    public int SemesterId { get; set; }

    [DisplayName("Subject")]
    public int SubjectId { get; set; }

    [DisplayName("Day of Week")]
    public int DayOfWeek { get; set; } // 1 = Monday, ..., 7 = Sunday

    [DisplayName("Start Time")]
    public TimeSpan StartTime { get; set; }

    [DisplayName("End Time")]
    public TimeSpan EndTime { get; set; }

    [StringLength(100)]
    [DisplayName("Room")]
    public string Room { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Created Date")]
    public DateTime CreatedDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    // Navigation Properties
    [ForeignKey("BatchId")]
    public virtual Batch Batch { get; set; }

    [ForeignKey("SectionId")]
    public virtual BatchSection Section { get; set; }

    [ForeignKey("SemesterId")]
    public virtual Semester Semester { get; set; }

    [ForeignKey("SubjectId")]
    public virtual Subject Subject { get; set; }

    [ForeignKey("ActionBy")]
    public virtual Employee ActionByNavigation { get; set; }
}
