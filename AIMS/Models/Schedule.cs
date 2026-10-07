using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIMS.Models;

public partial class Schedule
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Batch")]
    public int BatchId { get; set; }

    [DisplayName("Section")]
    public int SectionId { get; set; }

    [DisplayName("Subject")]
    public int SubjectId { get; set; }

    [DisplayName("Semester")]
    public int SemesterId { get; set; }

    [DisplayName("Instructor")]
    public int InstructorId { get; set; } // Foreign Key to Employee

    [Required]
    [StringLength(50)]
    [DisplayName("Schedule Type")]
    public string ScheduleType { get; set; } // e.g., "Regular Class", "Midterm Exam", "Final Exam", "Lab Session", "Make-up Class", "Quiz"

    [Column(TypeName = "date")]
    [DisplayName("Schedule Date")]
    [DataType(DataType.Date)]
    public DateTime ScheduleDate { get; set; }

    [DisplayName("Start Time")]
    public TimeSpan StartTime { get; set; }

    [DisplayName("End Time")]
    public TimeSpan EndTime { get; set; }

    [Required]
    [StringLength(100)]
    [DisplayName("Room/Venue")]
    public string Room { get; set; }

    [StringLength(250)]
    [DisplayName("Remarks")]
    public string Remarks { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; } // Foreign Key to Employee (who created it)

    [Column(TypeName = "datetime")]
    [DisplayName("Created Date")]
    public DateTime CreatedDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("BatchId")]
    public virtual Batch Batch { get; set; }

    [ForeignKey("SectionId")]
    public virtual BatchSection Section { get; set; }

    [ForeignKey("SubjectId")]
    public virtual Subject Subject { get; set; }

    [ForeignKey("SemesterId")]
    public virtual Semester Semester { get; set; }

    [ForeignKey("InstructorId")]
    public virtual Employee Instructor { get; set; }

    [ForeignKey("ActionBy")]
    public virtual Employee ActionByNavigation { get; set; }
}
