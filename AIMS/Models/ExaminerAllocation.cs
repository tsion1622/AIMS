using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIMS.Models;

public partial class ExaminerAllocation
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Exam Session")]
    public int ExamSessionId { get; set; }

    [DisplayName("Subject")]
    public int SubjectId { get; set; }

    [DisplayName("Section")]
    public int SectionId { get; set; }

    [DisplayName("Examiner")]
    public int ExaminerId { get; set; }

    [Column(TypeName = "date")]
    [DisplayName("Exam Date")]
    [DataType(DataType.Date)]
    public DateTime? ExamDate { get; set; }

    [DisplayName("Start Time")]
    public TimeSpan? StartTime { get; set; }

    [DisplayName("End Time")]
    public TimeSpan? EndTime { get; set; }

    [StringLength(100)]
    [DisplayName("Room/Venue")]
    public string Room { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Allocated Date")]
    public DateTime AllocatedDate { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    // Navigation Properties
    [ForeignKey("ExamSessionId")]
    [InverseProperty("ExaminerAllocations")]
    public virtual ExamSession ExamSession { get; set; }

    [ForeignKey("SubjectId")]
    public virtual Subject Subject { get; set; }

    [ForeignKey("SectionId")]
    public virtual BatchSection Section { get; set; }

    [ForeignKey("ExaminerId")]
    public virtual Employee Examiner { get; set; }

    [ForeignKey("ActionBy")]
    public virtual Employee ActionByNavigation { get; set; }
}
