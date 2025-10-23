using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class GradeSubmission
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Instruction Allocation")]
    public int InstructionAllocationId { get; set; }

    [DisplayName("Submitted By")]
    public int SubmittedBy { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Submission Date")]
    public DateTime SubmissionDate { get; set; }

    [DisplayName("Approval Status")]
    public int? ApprovalStatusId { get; set; }

    [DisplayName("Approved By")]
    public int? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Approved Date")]
    public DateTime? ApprovedDate { get; set; }

    [DisplayName("Approver Memo")]
    public string ApproverMemo { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ApprovalStatusId")]
    [InverseProperty("GradeSubmissions")]
    public virtual ApprovalStatus ApprovalStatus { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("GradeSubmissionApprovedByNavigations")]
    public virtual Employee ApprovedByNavigation { get; set; }

    [ForeignKey("InstructionAllocationId")]
    [InverseProperty("GradeSubmissions")]
    public virtual InstructorAllocation InstructionAllocation { get; set; }

    [ForeignKey("SubmittedBy")]
    [InverseProperty("GradeSubmissionSubmittedByNavigations")]
    public virtual Employee SubmittedByNavigation { get; set; }
}
