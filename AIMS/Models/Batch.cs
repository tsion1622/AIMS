using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Batch
{
    [Key]
    [DisplayName("Id")]
    public int Id { get; set; }

    [DisplayName("Branch")]
    public int BranchId { get; set; }

    [DisplayName("Steam")]
    public int SteamId { get; set; }

    [DisplayName("Grade Level")]
    public int GradeLevelId { get; set; }

    [DisplayName("Academic Year")]
    public int AcademicYearId { get; set; }

    [DisplayName("Admission Type")]
    public int AdmissionTypeId { get; set; }

    [DisplayName("Number Of Sections")]
    public int NumberOfSections { get; set; }

    [DisplayName("Is Active")]
    public bool IsActive { get; set; }

    [ScaffoldColumn(false)]
    [DisplayName("Is Deleted")]
    public bool IsDeleted { get; set; }

    [ForeignKey("AcademicYearId")]
    [InverseProperty("Batches")]
    public virtual AcademicYear AcademicYear { get; set; }

    [ForeignKey("AdmissionTypeId")]
    [InverseProperty("Batches")]
    public virtual AdmissionType AdmissionType { get; set; }

    [InverseProperty("Batch")]
    public virtual ICollection<BatchBasedFeeEstimation> BatchBasedFeeEstimations { get; set; } = new List<BatchBasedFeeEstimation>();

    [InverseProperty("Batch")]
    public virtual ICollection<BatchSection> BatchSections { get; set; } = new List<BatchSection>();

    [ForeignKey("BranchId")]
    [InverseProperty("Batches")]
    public virtual Branch Branch { get; set; }

    [ForeignKey("GradeLevelId")]
    [InverseProperty("Batches")]
    public virtual GradeLevel GradeLevel { get; set; }

    [InverseProperty("Batch")]
    public virtual ICollection<HomeRoomTeacher> HomeRoomTeachers { get; set; } = new List<HomeRoomTeacher>();

    [InverseProperty("Batch")]
    public virtual ICollection<InstructorAllocation> InstructorAllocations { get; set; } = new List<InstructorAllocation>();

    [ForeignKey("SteamId")]
    [InverseProperty("Batches")]
    public virtual Stream Steam { get; set; }

    [InverseProperty("Batch")]
    public virtual ICollection<StudentBatch> StudentBatches { get; set; } = new List<StudentBatch>();
}
