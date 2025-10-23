using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Chat
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Sender")]
    public int SenderId { get; set; }

    [DisplayName("Receiver")]
    public int ReceiverId { get; set; }

    [Required]
    [StringLength(250)]
    [DisplayName("Message")]
    public string Message { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Chat Date")]
    public DateTime ChatDate { get; set; }

    [DisplayName("Is Viewed")]
    public bool IsViewed { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ReceiverId")]
    [InverseProperty("ChatReceivers")]
    public virtual Employee Receiver { get; set; }

    [ForeignKey("SenderId")]
    [InverseProperty("ChatSenders")]
    public virtual Employee Sender { get; set; }
}
