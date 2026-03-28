using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Employee
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [StringLength(25)]
    [DisplayName("Record Number")]
    public string RecordNumber { get; set; }

    [DisplayName("Title")]
    public int TitleId { get; set; }

    [Required]
    [StringLength(20)]
    [DisplayName("First Name")]
    public string FirstName { get; set; }

    [Required]
    [StringLength(20)]
    [DisplayName("Middle Name")]
    public string MiddleName { get; set; }

    [StringLength(20)]
    [DisplayName("Last Name")]
    public string LastName { get; set; }

    [DisplayName("Sex")]
    public int SexId { get; set; }

    [StringLength(50)]
    [DisplayName("Date Of Birth")]
    public string DateOfBirth { get; set; }

    [DisplayName("Status")]
    public int StatusId { get; set; }

    [Column(TypeName = "datetime")]
    [DisplayName("Created Date")]
    public DateTime CreatedDate { get; set; }

    [DisplayName("Action By")]
    public int? ActionBy { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("ActionBy")]
    [InverseProperty("InverseActionByNavigation")]
    public virtual Employee ActionByNavigation { get; set; }

    [InverseProperty("Receiver")]
    public virtual ICollection<Chat> ChatReceivers { get; set; } = new List<Chat>();

    [InverseProperty("Sender")]
    public virtual ICollection<Chat> ChatSenders { get; set; } = new List<Chat>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeAddress> EmployeeAddresses { get; set; } = new List<EmployeeAddress>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeAward> EmployeeAwards { get; set; } = new List<EmployeeAward>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeDependant> EmployeeDependants { get; set; } = new List<EmployeeDependant>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeDocument> EmployeeDocuments { get; set; } = new List<EmployeeDocument>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeEducationalBackground> EmployeeEducationalBackgrounds { get; set; } = new List<EmployeeEducationalBackground>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeEmergencyContact> EmployeeEmergencyContacts { get; set; } = new List<EmployeeEmergencyContact>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeImage> EmployeeImages { get; set; } = new List<EmployeeImage>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeJobPositionSalary> EmployeeJobPositionSalaries { get; set; } = new List<EmployeeJobPositionSalary>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeLanguageSkill> EmployeeLanguageSkills { get; set; } = new List<EmployeeLanguageSkill>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeLicense> EmployeeLicenses { get; set; } = new List<EmployeeLicense>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeMaritalInformation> EmployeeMaritalInformations { get; set; } = new List<EmployeeMaritalInformation>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<EmployeeSalaryIncrement> EmployeeSalaryIncrements { get; set; } = new List<EmployeeSalaryIncrement>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();

    [InverseProperty("Employee")]
    public virtual ICollection<EmployeeTraining> EmployeeTrainings { get; set; } = new List<EmployeeTraining>();

    [InverseProperty("ApprovedByNavigation")]
    public virtual ICollection<GradeSubmission> GradeSubmissionApprovedByNavigations { get; set; } = new List<GradeSubmission>();

    [InverseProperty("SubmittedByNavigation")]
    public virtual ICollection<GradeSubmission> GradeSubmissionSubmittedByNavigations { get; set; } = new List<GradeSubmission>();

    [InverseProperty("User")]
    public virtual ICollection<HomeRoomTeacher> HomeRoomTeachers { get; set; } = new List<HomeRoomTeacher>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<InstructorAllocation> InstructorAllocationActionByNavigations { get; set; } = new List<InstructorAllocation>();

    [InverseProperty("User")]
    public virtual ICollection<InstructorAllocation> InstructorAllocationUsers { get; set; } = new List<InstructorAllocation>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<Employee> InverseActionByNavigation { get; set; } = new List<Employee>();

    [InverseProperty("Employee")]
    public virtual ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();

    [InverseProperty("Employee")]
    public virtual ICollection<NotificationReceiver> NotificationReceivers { get; set; } = new List<NotificationReceiver>();

    [InverseProperty("PostedByNavigation")]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<OrganizationStructure> OrganizationStructures { get; set; } = new List<OrganizationStructure>();

    [ForeignKey("SexId")]
    [InverseProperty("Employees")]
    public virtual Sex Sex { get; set; }

    [ForeignKey("StatusId")]
    [InverseProperty("Employees")]
    public virtual EmployeeStatus Status { get; set; }

    [InverseProperty("Employee")]
    public virtual ICollection<StoreAllocation> StoreAllocations { get; set; } = new List<StoreAllocation>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<StudentAttendance> StudentAttendances { get; set; } = new List<StudentAttendance>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<StudentBatch> StudentBatches { get; set; } = new List<StudentBatch>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<StudentGrade> StudentGrades { get; set; } = new List<StudentGrade>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<StudentPaymentApproval> StudentPaymentApprovals { get; set; } = new List<StudentPaymentApproval>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<StudentPayment> StudentPayments { get; set; } = new List<StudentPayment>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<StudentRequiredFee> StudentRequiredFees { get; set; } = new List<StudentRequiredFee>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<StudentSemesterMark> StudentSemesterMarks { get; set; } = new List<StudentSemesterMark>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<StudentYearMark> StudentYearMarks { get; set; } = new List<StudentYearMark>();

    [InverseProperty("ActionByNavigation")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    [ForeignKey("TitleId")]
    [InverseProperty("Employees")]
    public virtual Title Title { get; set; }

    [InverseProperty("Employee")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
