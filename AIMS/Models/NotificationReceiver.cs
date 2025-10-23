using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class NotificationReceiver
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Notification")]
    public int? NotificationId { get; set; }

    [DisplayName("Employee")]
    public int? EmployeeId { get; set; }

    [DisplayName("Is Viewed")]
    public bool IsViewed { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("NotificationReceivers")]
    public virtual Employee Employee { get; set; }

    [ForeignKey("NotificationId")]
    [InverseProperty("NotificationReceivers")]
    public virtual Notification Notification { get; set; }
}
