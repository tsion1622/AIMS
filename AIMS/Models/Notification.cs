using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Notification
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [Required]
    [StringLength(250)]
    [DisplayName("Subject")]
    public string Subject { get; set; }

    [Required]
    [Column(TypeName = "ntext")]
    [DisplayName("Message")]
    public string Message { get; set; }

    [DisplayName("Posted By")]
    public int PostedBy { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Posted Date")]
    public DateTime PostedDate { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("End Date")]
    public DateTime? EndDate { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [InverseProperty("Notification")]
    public virtual ICollection<NotificationReceiver> NotificationReceivers { get; set; } = new List<NotificationReceiver>();

    [ForeignKey("PostedBy")]
    [InverseProperty("Notifications")]
    public virtual Employee PostedByNavigation { get; set; }
}
