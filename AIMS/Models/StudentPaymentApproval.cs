using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class StudentPaymentApproval
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Student Pament")]
    public int StudentPamentId { get; set; }

    [DisplayName("Status")]
    public int StatusId { get; set; }

    [StringLength(250)]
    [DisplayName("Remark")]
    public string Remark { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Action Date")]
    public DateTime ActionDate { get; set; }

    [DisplayName("Action By")]
    public int ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("StudentPaymentApprovals")]
    public virtual Employee ActionByNavigation { get; set; }

    [ForeignKey("StudentPamentId")]
    [InverseProperty("StudentPaymentApprovals")]
    public virtual StudentPayment StudentPament { get; set; }
}
