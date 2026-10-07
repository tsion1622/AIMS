using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIMS.Models;

public partial class ExamSession
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Session Name")]
    public string Name { get; set; }

    [DisplayName("Semester")]
    public int SemesterId { get; set; }

    [DisplayName("Batch")]
    public int BatchId { get; set; }

    [Column(TypeName = "date")]
    [DisplayName("Start Date")]
    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [Column(TypeName = "date")]
    [DisplayName("End Date")]
    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [StringLength(250)]
    [DisplayName("Description")]
    public string Description { get; set; }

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
    [ForeignKey("SemesterId")]
    public virtual Semester Semester { get; set; }

    [ForeignKey("BatchId")]
    public virtual Batch Batch { get; set; }

    [ForeignKey("ActionBy")]
    public virtual Employee ActionByNavigation { get; set; }

    [InverseProperty("ExamSession")]
    public virtual ICollection<ExaminerAllocation> ExaminerAllocations { get; set; } = new List<ExaminerAllocation>();
}
