using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class AIMSContext : DbContext
{
    public AIMSContext()
    {
    }

    public AIMSContext(DbContextOptions<AIMSContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AcademicInstitution> AcademicInstitutions { get; set; }

    public virtual DbSet<AcademicStatus> AcademicStatuses { get; set; }

    public virtual DbSet<AcademicYear> AcademicYears { get; set; }

    public virtual DbSet<AddressType> AddressTypes { get; set; }

    public virtual DbSet<AddressTypeOption> AddressTypeOptions { get; set; }

    public virtual DbSet<AdmissionType> AdmissionTypes { get; set; }

    public virtual DbSet<AllocationStudent> AllocationStudents { get; set; }

    public virtual DbSet<Application> Applications { get; set; }

    public virtual DbSet<ApprovalStatus> ApprovalStatuses { get; set; }

    public virtual DbSet<Assessment> Assessments { get; set; }

    public virtual DbSet<AssessmentResult> AssessmentResults { get; set; }

    public virtual DbSet<AssessmentType> AssessmentTypes { get; set; }

    public virtual DbSet<AwardLevel> AwardLevels { get; set; }

    public virtual DbSet<Bank> Banks { get; set; }

    public virtual DbSet<BankAccount> BankAccounts { get; set; }

    public virtual DbSet<Batch> Batches { get; set; }

    public virtual DbSet<BatchBasedFeeEstimation> BatchBasedFeeEstimations { get; set; }

    public virtual DbSet<BatchSection> BatchSections { get; set; }

    public virtual DbSet<BloodType> BloodTypes { get; set; }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<BranchDepartment> BranchDepartments { get; set; }

    public virtual DbSet<Chat> Chats { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<CriteriaType> CriteriaTypes { get; set; }

    public virtual DbSet<Deduction> Deductions { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<DepartmentCategory> DepartmentCategories { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<DocumentCategory> DocumentCategories { get; set; }

    public virtual DbSet<DocumentFile> DocumentFiles { get; set; }

    public virtual DbSet<DocumentType> DocumentTypes { get; set; }

    public virtual DbSet<EducationalLevel> EducationalLevels { get; set; }

    public virtual DbSet<EmergencyContactAddress> EmergencyContactAddresses { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeAddress> EmployeeAddresses { get; set; }

    public virtual DbSet<EmployeeAward> EmployeeAwards { get; set; }

    public virtual DbSet<EmployeeDependant> EmployeeDependants { get; set; }

    public virtual DbSet<EmployeeDocument> EmployeeDocuments { get; set; }

    public virtual DbSet<EmployeeEducationalBackground> EmployeeEducationalBackgrounds { get; set; }

    public virtual DbSet<EmployeeEmergencyContact> EmployeeEmergencyContacts { get; set; }

    public virtual DbSet<EmployeeImage> EmployeeImages { get; set; }

    public virtual DbSet<EmployeeJobPositionSalary> EmployeeJobPositionSalaries { get; set; }

    public virtual DbSet<EmployeeLanguageSkill> EmployeeLanguageSkills { get; set; }

    public virtual DbSet<EmployeeLicense> EmployeeLicenses { get; set; }

    public virtual DbSet<EmployeeMaritalInformation> EmployeeMaritalInformations { get; set; }

    public virtual DbSet<EmployeeSalaryIncrement> EmployeeSalaryIncrements { get; set; }

    public virtual DbSet<EmployeeSkill> EmployeeSkills { get; set; }

    public virtual DbSet<EmployeeStatus> EmployeeStatuses { get; set; }

    public virtual DbSet<EmployeeTraining> EmployeeTrainings { get; set; }

    public virtual DbSet<EmployementType> EmployementTypes { get; set; }

    public virtual DbSet<FileType> FileTypes { get; set; }

    public virtual DbSet<FeeType> FeeTypes { get; set; }

    public virtual DbSet<FeeTypeDetail> FeeTypeDetails { get; set; }

    public virtual DbSet<FieldOfStudy> FieldOfStudies { get; set; }

    public virtual DbSet<GradeLevel> GradeLevels { get; set; }

    public virtual DbSet<GradeSubmission> GradeSubmissions { get; set; }

    public virtual DbSet<HomeRoomTeacher> HomeRoomTeachers { get; set; }

    public virtual DbSet<InstructorAllocation> InstructorAllocations { get; set; }

    public virtual DbSet<JobDescription> JobDescriptions { get; set; }

    public virtual DbSet<JobPosition> JobPositions { get; set; }

    public virtual DbSet<JobPositionSalary> JobPositionSalaries { get; set; }

    public virtual DbSet<JobTitle> JobTitles { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<LeaveRequest> LeaveRequests { get; set; }

    public virtual DbSet<LeaveType> LeaveTypes { get; set; }

    public virtual DbSet<LessonPlan> LessonPlans { get; set; }

    public virtual DbSet<License> Licenses { get; set; }

    public virtual DbSet<MaritalStatus> MaritalStatuses { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<MaterialType> MaterialTypes { get; set; }

    public virtual DbSet<MaterialsFile> MaterialsFiles { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<MenuCategory> MenuCategories { get; set; }

    public virtual DbSet<MenuType> MenuTypes { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<NotificationReceiver> NotificationReceivers { get; set; }

    public virtual DbSet<Organization> Organizations { get; set; }

    public virtual DbSet<OrganizationStructure> OrganizationStructures { get; set; }

    public virtual DbSet<PaymentMode> PaymentModes { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<Rank> Ranks { get; set; }

    public virtual DbSet<Relationship> Relationships { get; set; }

    public virtual DbSet<RequiredFeePayment> RequiredFeePayments { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RoleApplication> RoleApplications { get; set; }

    public virtual DbSet<RolesMenu> RolesMenus { get; set; }

    public virtual DbSet<SalaryIncrementReason> SalaryIncrementReasons { get; set; }

    public virtual DbSet<SalaryScale> SalaryScales { get; set; }

    public virtual DbSet<ScholarshipType> ScholarshipTypes { get; set; }

    public virtual DbSet<Semester> Semesters { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<Sex> Sexes { get; set; }

    public virtual DbSet<Shelf> Shelfs { get; set; }

    public virtual DbSet<ShelfSlot> ShelfSlots { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<Sponsor> Sponsors { get; set; }

    public virtual DbSet<StatusByMark> StatusByMarks { get; set; }

    public virtual DbSet<StatusByNumberOfSubject> StatusByNumberOfSubjects { get; set; }

    public virtual DbSet<StatusBySubject> StatusBySubjects { get; set; }

    public virtual DbSet<Store> Stores { get; set; }

    public virtual DbSet<StoreAllocation> StoreAllocations { get; set; }

    public virtual DbSet<StoreType> StoreTypes { get; set; }

    public virtual DbSet<Stream> Streams { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentAccount> StudentAccounts { get; set; }

    public virtual DbSet<StudentAddress> StudentAddresses { get; set; }

    public virtual DbSet<StudentAttendance> StudentAttendances { get; set; }

    public virtual DbSet<StudentBatch> StudentBatches { get; set; }

    public virtual DbSet<StudentDocument> StudentDocuments { get; set; }

    public virtual DbSet<StudentGrade> StudentGrades { get; set; }

    public virtual DbSet<StudentImage> StudentImages { get; set; }

    public virtual DbSet<StudentMessage> StudentMessages { get; set; }

    public virtual DbSet<StudentPayment> StudentPayments { get; set; }

    public virtual DbSet<StudentPaymentApproval> StudentPaymentApprovals { get; set; }

    public virtual DbSet<StudentRequiredFee> StudentRequiredFees { get; set; }

    public virtual DbSet<StudentScholarship> StudentScholarships { get; set; }

    public virtual DbSet<StudentSemesterMark> StudentSemesterMarks { get; set; }

    public virtual DbSet<StudentSponsor> StudentSponsors { get; set; }

    public virtual DbSet<StudentStatus> StudentStatuses { get; set; }

    public virtual DbSet<StudentTraining> StudentTrainings { get; set; }

    public virtual DbSet<StudentYearMark> StudentYearMarks { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<SubjectCategory> SubjectCategories { get; set; }

    public virtual DbSet<Title> Titles { get; set; }

    public virtual DbSet<Training> Trainings { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserEmail> UserEmails { get; set; }

    public virtual DbSet<UserLogon> UserLogons { get; set; }

    public virtual DbSet<UserPassword> UserPasswords { get; set; }

    public virtual DbSet<UserPasswordReset> UserPasswordResets { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("name=AIMSConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AcademicInstitution>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Country).WithMany(p => p.AcademicInstitutions).HasConstraintName("FK_AcademicInstitutions_Countries");
        });

        modelBuilder.Entity<AcademicStatus>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsPass).HasDefaultValue(true);
        });

        modelBuilder.Entity<AcademicYear>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<AddressType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<AddressTypeOption>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AddressType).WithMany(p => p.AddressTypeOptions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AddressTypeOptions_AddressTypes");
        });

        modelBuilder.Entity<AdmissionType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<AllocationStudent>(entity =>
        {
            entity.HasOne(d => d.Allocation).WithMany(p => p.AllocationStudents)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AllocationStudents_InstructorAllocations");

            entity.HasOne(d => d.StudentBatch).WithMany(p => p.AllocationStudents)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AllocationStudents_StudentBatches");
        });

        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Systems");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<ApprovalStatus>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Assessment>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Allocation).WithMany(p => p.Assessments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assessments_TeachersAllocations");

            entity.HasOne(d => d.AssessmentType).WithMany(p => p.Assessments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assessments_AssessmentTypes");
        });

        modelBuilder.Entity<AssessmentResult>(entity =>
        {
            entity.HasOne(d => d.Assessment).WithMany(p => p.AssessmentResults)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssessmentResults_Assessments");

            entity.HasOne(d => d.StudentBatch).WithMany(p => p.AssessmentResults)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssessmentResults_StudentBatches");
        });

        modelBuilder.Entity<AssessmentType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<AwardLevel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_AwardLeves");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Bank>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<BankAccount>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Bank).WithMany(p => p.BankAccounts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BankAccounts_Banks");
        });

        modelBuilder.Entity<Batch>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AcademicYear).WithMany(p => p.Batches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Batches_Batches");

            entity.HasOne(d => d.AdmissionType).WithMany(p => p.Batches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Batches_AdmissionTypes");

            entity.HasOne(d => d.Branch).WithMany(p => p.Batches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Batches_Branches");

            entity.HasOne(d => d.GradeLevel).WithMany(p => p.Batches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Batches_GradeLevels");

            entity.HasOne(d => d.Steam).WithMany(p => p.Batches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Batches_Streams");
        });

        modelBuilder.Entity<BatchBasedFeeEstimation>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Batch).WithMany(p => p.BatchBasedFeeEstimations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BatchBasedFeeEstimations_Batches");

            entity.HasOne(d => d.FeeType).WithMany(p => p.BatchBasedFeeEstimations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BatchBasedFeeEstimations_FeeTypes");
        });

        modelBuilder.Entity<BatchSection>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Batch).WithMany(p => p.BatchSections)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BatchSections_Batches");
        });

        modelBuilder.Entity<BloodType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<BranchDepartment>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Branch).WithMany(p => p.BranchDepartments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BranchDepartments_Branches");

            entity.HasOne(d => d.Department).WithMany(p => p.BranchDepartments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BranchDepartments_Departments");

            entity.HasOne(d => d.OrganizationStructure).WithMany(p => p.BranchDepartments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BranchDepartments_OrganizationStructures");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasConstraintName("FK_BranchDepartments_BranchDepartments1");
        });

        modelBuilder.Entity<Chat>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Receiver).WithMany(p => p.ChatReceivers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chats_EmployeesforReceiver");

            entity.HasOne(d => d.Sender).WithMany(p => p.ChatSenders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chats_EmployeesforSender");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<CriteriaType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Deduction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_DeductionTypes");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.DepartmentCategory).WithMany(p => p.Departments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Departments_DepartmentCategories");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasConstraintName("FK_Departments_Departments");
        });

        modelBuilder.Entity<DepartmentCategory>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.Documents)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Documents_Employees");

            entity.HasOne(d => d.Category).WithMany(p => p.Documents)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Documents_DocumentCategories");

            entity.HasOne(d => d.ShelfSlot).WithMany(p => p.Documents).HasConstraintName("FK_Documents_ShelfSlots");
        });

        modelBuilder.Entity<DocumentCategory>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.DocumentType).WithMany(p => p.DocumentCategories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DocumentCategories_DocumentTypes");
        });

        modelBuilder.Entity<DocumentFile>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Document).WithMany(p => p.DocumentFiles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DocumentFiles_Documents");
        });

        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<EducationalLevel>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<EmergencyContactAddress>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(true);

            entity.HasOne(d => d.AddressType).WithMany(p => p.EmergencyContactAddresses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmergencyContactAddresses_AddressTypes");

            entity.HasOne(d => d.EmergencyContact).WithMany(p => p.EmergencyContactAddresses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmergencyContactAddresses_EmployeeEmergencyContacts");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.InverseActionByNavigation).HasConstraintName("FK_Employees_Employees");

            entity.HasOne(d => d.Sex).WithMany(p => p.Employees)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employees_Sexes");

            entity.HasOne(d => d.Status).WithMany(p => p.Employees)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employees_EmployeeStatuses");

            entity.HasOne(d => d.Title).WithMany(p => p.Employees)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employees_Titles");
        });

        modelBuilder.Entity<EmployeeAddress>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(true);

            entity.HasOne(d => d.AddressType).WithMany(p => p.EmployeeAddresses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeAddresses_AddressTypes");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeAddresses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeAddresses_Employees");
        });

        modelBuilder.Entity<EmployeeAward>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AwardLevel).WithMany(p => p.EmployeeAwards)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeAwards_EAwardLevels");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeAwards)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeAwards_Employees");
        });

        modelBuilder.Entity<EmployeeDependant>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeDependants)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeDependants_Employees");

            entity.HasOne(d => d.Relationship).WithMany(p => p.EmployeeDependants)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeDependants_Relationships");

            entity.HasOne(d => d.Sex).WithMany(p => p.EmployeeDependants)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeDependants_Sexes");
        });

        modelBuilder.Entity<EmployeeDocument>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Document).WithMany(p => p.EmployeeDocuments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeDocuments_Documents");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeDocuments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeDocuments_Employees");
        });

        modelBuilder.Entity<EmployeeEducationalBackground>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_EducationalBackgrounds");

            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AcademicInstitution).WithMany(p => p.EmployeeEducationalBackgrounds)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeEducationalBackgrounds_AcademicInstitutions");

            entity.HasOne(d => d.EducationalLevel).WithMany(p => p.EmployeeEducationalBackgrounds)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeEducationalBackgrounds_EducationalLevels");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeEducationalBackgrounds)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeEducationalBackgrounds_Employees");

            entity.HasOne(d => d.FiledOfStudy).WithMany(p => p.EmployeeEducationalBackgrounds)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeEducationalBackgrounds_FieldOfStudies");
        });

        modelBuilder.Entity<EmployeeEmergencyContact>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeEmergencyContacts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeEmergencyContacts_Employees");

            entity.HasOne(d => d.Relationship).WithMany(p => p.EmployeeEmergencyContacts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeEmergencyContacts_Relationships");

            entity.HasOne(d => d.Sex).WithMany(p => p.EmployeeEmergencyContacts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeEmergencyContacts_Sexes");
        });

        modelBuilder.Entity<EmployeeImage>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeImages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeImages_Employees");
        });

        modelBuilder.Entity<EmployeeJobPositionSalary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_EmployeeJobPositions");

            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeJobPositionSalaries)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeJobPositions_Employees");

            entity.HasOne(d => d.EmployementType).WithMany(p => p.EmployeeJobPositionSalaries)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeJobPositions_EmployementTypes");

            entity.HasOne(d => d.JobPositionSalar).WithMany(p => p.EmployeeJobPositionSalaries)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeJobPositions_JobPositions");

            entity.HasOne(d => d.Position).WithMany(p => p.EmployeeJobPositionSalaries)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeJobPositions_Positions");
        });

        modelBuilder.Entity<EmployeeLanguageSkill>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeLanguageSkills)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeLanguageSkills_Employees");

            entity.HasOne(d => d.Language).WithMany(p => p.EmployeeLanguageSkills)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeLanguageSkills_Languages");
        });

        modelBuilder.Entity<EmployeeLicense>(entity =>
        {
            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeLicenses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeLicenses_Employees");

            entity.HasOne(d => d.License).WithMany(p => p.EmployeeLicenses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeLicenses_Licenses");
        });

        modelBuilder.Entity<EmployeeMaritalInformation>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeMaritalInformations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeMaritalInformations_Employees");
        });

        modelBuilder.Entity<EmployeeSalaryIncrement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_EmployeeSalaries");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeductible).HasDefaultValue(true);

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.EmployeeSalaryIncrements)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeSalaries_Employees");

            entity.HasOne(d => d.EmployeeJobPositionSalary).WithMany(p => p.EmployeeSalaryIncrements)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeSalaryIncrements_EmployeeJobPositionSalaries");

            entity.HasOne(d => d.SalaryPlantingReason).WithMany(p => p.EmployeeSalaryIncrements)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeSalaryIncrements_SalaryPlantingReasons");
        });

        modelBuilder.Entity<EmployeeSkill>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeSkills)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeSkills_Employees");

            entity.HasOne(d => d.Skill).WithMany(p => p.EmployeeSkills)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeSkills_Skills");
        });

        modelBuilder.Entity<EmployeeStatus>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<EmployeeTraining>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeTrainings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeTrainings_Employees");

            entity.HasOne(d => d.Training).WithMany(p => p.EmployeeTrainings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeTrainings_Trainings");
        });

        modelBuilder.Entity<EmployementType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<FileType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FileType__3214EC077DE5CAC6");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<FeeType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<FeeTypeDetail>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.FeeType).WithMany(p => p.FeeTypeDetails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FeeTypeDetails_FeeTypes");
        });

        modelBuilder.Entity<FieldOfStudy>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<GradeLevel>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.PreviousGradeLevel).WithMany(p => p.InversePreviousGradeLevel).HasConstraintName("FK_GradeLevels_GradeLevels");
        });

        modelBuilder.Entity<GradeSubmission>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ApprovalStatus).WithMany(p => p.GradeSubmissions).HasConstraintName("FK_GradeSubmissions_ApprovalStatuses");

            entity.HasOne(d => d.ApprovedByNavigation).WithMany(p => p.GradeSubmissionApprovedByNavigations).HasConstraintName("FK_GradeSubmissions_Employees1");

            entity.HasOne(d => d.InstructionAllocation).WithMany(p => p.GradeSubmissions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GradeSubmissions_InstructorAllocations");

            entity.HasOne(d => d.SubmittedByNavigation).WithMany(p => p.GradeSubmissionSubmittedByNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GradeSubmissions_Employees");
        });

        modelBuilder.Entity<HomeRoomTeacher>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Batch).WithMany(p => p.HomeRoomTeachers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HomeRoomTeachers_Batches");

            entity.HasOne(d => d.User).WithMany(p => p.HomeRoomTeachers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HomeRoomTeachers_Users");
        });

        modelBuilder.Entity<InstructorAllocation>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.InstructorAllocationActionByNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorAllocations_ActionBy");

            entity.HasOne(d => d.Batch).WithMany(p => p.InstructorAllocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorAllocations_Batches");

            entity.HasOne(d => d.Section).WithMany(p => p.InstructorAllocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorAllocations_BatchSections");

            entity.HasOne(d => d.Semester).WithMany(p => p.InstructorAllocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorAllocations_Semesters");

            entity.HasOne(d => d.Subject).WithMany(p => p.InstructorAllocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorAllocations_Subjects");

            entity.HasOne(d => d.User).WithMany(p => p.InstructorAllocationUsers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorAllocations_Employees");
        });

        modelBuilder.Entity<JobDescription>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.JobPosition).WithMany(p => p.JobDescriptions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobDescriptions_JobPositions");
        });

        modelBuilder.Entity<JobPosition>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.BranchDepartment).WithMany(p => p.JobPositions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobPositions_BranchDepartments");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.JobPositions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobPositions_JobTitles");

            entity.HasOne(d => d.Rank).WithMany(p => p.JobPositions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobPositions_Ranks");
        });

        modelBuilder.Entity<JobPositionSalary>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.JobPosition).WithMany(p => p.JobPositionSalaries)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobPositionSalaries_JobPositions");

            entity.HasOne(d => d.SalaryScale).WithMany(p => p.JobPositionSalaries)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobPositionSalaries_SalaryScales");
        });

        modelBuilder.Entity<JobTitle>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Employee).WithMany(p => p.LeaveRequests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveRequests_Employees");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.LeaveRequests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveRequests_LeaveTypes");
        });

        modelBuilder.Entity<LeaveType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<LessonPlan>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Allocation).WithMany(p => p.LessonPlans)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LessonPlans_InstructorAllocations");
        });

        modelBuilder.Entity<License>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Material__3214EC07B57160A8");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.HasOne(d => d.MaterialType).WithMany(p => p.Materials)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Materials_MaterialTypes");
        });

        modelBuilder.Entity<MaterialType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Material__3214EC07211368FA");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<MaterialsFile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Material__3214EC07D7B5FC8C");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.HasOne(d => d.FileType).WithMany(p => p.MaterialsFiles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaterialsFiles_FileTypes");
            entity.HasOne(d => d.Material).WithMany(p => p.MaterialsFiles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaterialsFiles_Materials");
        });

        modelBuilder.Entity<MaritalStatus>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.MenuCategory).WithMany(p => p.Menus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Menus_MenuCategory");
        });

        modelBuilder.Entity<MenuCategory>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Application).WithMany(p => p.MenuCategories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MenuCategory_Applications");

            entity.HasOne(d => d.MenuType).WithMany(p => p.MenuCategories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MenuCategory_MenuTypes");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasConstraintName("FK_MenuCategory_MenuCategory");
        });

        modelBuilder.Entity<MenuType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.PostedByNavigation).WithMany(p => p.Notifications)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notifications_Employees");
        });

        modelBuilder.Entity<NotificationReceiver>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Employee).WithMany(p => p.NotificationReceivers).HasConstraintName("FK_NotificationReceivers_Employees");

            entity.HasOne(d => d.Notification).WithMany(p => p.NotificationReceivers).HasConstraintName("FK_NotificationReceivers_Notifications");
        });

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<OrganizationStructure>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AcademicYear).WithMany(p => p.OrganizationStructures).HasConstraintName("FK_OrganizationStructures_AcademicYears");

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.OrganizationStructures)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrganizationStructures_Employees");
        });

        modelBuilder.Entity<PaymentMode>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Rank>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Relationship>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<RequiredFeePayment>(entity =>
        {
            entity.HasOne(d => d.RequiredFee).WithMany(p => p.RequiredFeePayments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RequiredFeePayments_StudentRequiredFees");

            entity.HasOne(d => d.StudentPayment).WithMany(p => p.RequiredFeePayments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RequiredFeePayments_StudentPayments");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<RoleApplication>(entity =>
        {
            entity.ToView("RoleApplications");
        });

        modelBuilder.Entity<RolesMenu>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Menu).WithMany(p => p.RolesMenus).HasConstraintName("FK_RolesMenus_Menus");

            entity.HasOne(d => d.Role).WithMany(p => p.RolesMenus).HasConstraintName("FK_RolesMenus_Roles");
        });

        modelBuilder.Entity<SalaryIncrementReason>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<SalaryScale>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<ScholarshipType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Semester>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Sex>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Shelf>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Store).WithMany(p => p.Shelves)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Shelfs_Stores");
        });

        modelBuilder.Entity<ShelfSlot>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Shelf).WithMany(p => p.ShelfSlots)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ShelfSlots_Shelfs");
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Sponsor>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<StatusByMark>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_StatusByMark");

            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.GradeLevel).WithMany(p => p.StatusByMarks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StatusByMark_GradeLevels");

            entity.HasOne(d => d.Stream).WithMany(p => p.StatusByMarks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StatusByMark_Streams");
        });

        modelBuilder.Entity<StatusByNumberOfSubject>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.GradeLeve).WithMany(p => p.StatusByNumberOfSubjects)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StatusByNumberOfSubjects_GradeLevels");

            entity.HasOne(d => d.Stream).WithMany(p => p.StatusByNumberOfSubjects)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StatusByNumberOfSubjects_Streams");
        });

        modelBuilder.Entity<StatusBySubject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_StatusBySubject");

            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.GradeLevel).WithMany(p => p.StatusBySubjects)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StatusBySubject_GradeLevels");

            entity.HasOne(d => d.Stream).WithMany(p => p.StatusBySubjects)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StatusBySubject_Streams");

            entity.HasOne(d => d.Subject).WithMany(p => p.StatusBySubjects)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StatusBySubject_Subjects");
        });

        modelBuilder.Entity<Store>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Branch).WithMany(p => p.Stores)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stores_Branches");

            entity.HasOne(d => d.StoreType).WithMany(p => p.Stores)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stores_StoreTypes");
        });

        modelBuilder.Entity<StoreAllocation>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Employee).WithMany(p => p.StoreAllocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StoreAllocations_Employees");

            entity.HasOne(d => d.Stoke).WithMany(p => p.StoreAllocations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StoreAllocations_Stores");
        });

        modelBuilder.Entity<StoreType>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Stream>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.Students)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Students_Employees");

            entity.HasOne(d => d.Nationality).WithMany(p => p.Students)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Students_Countries");

            entity.HasOne(d => d.Sex).WithMany(p => p.Students)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Students_Sexes");
        });

        modelBuilder.Entity<StudentAccount>(entity =>
        {
            entity.Property(e => e.FailureCount).HasDefaultValue(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Student).WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAccounts_Students");
        });

        modelBuilder.Entity<StudentAddress>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(true);

            entity.HasOne(d => d.AddressType).WithMany(p => p.StudentAddresses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAddresses_AddressTypes");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentAddresses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAddresses_Students");
        });

        modelBuilder.Entity<StudentAttendance>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.StudentAttendances)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAttendances_Users");

            entity.HasOne(d => d.Semester).WithMany(p => p.StudentAttendances)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAttendances_Semesters");

            entity.HasOne(d => d.StudentBatch).WithMany(p => p.StudentAttendances)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAttendances_StudentBatches");
        });

        modelBuilder.Entity<StudentBatch>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.StudentBatches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentBatches_Users");

            entity.HasOne(d => d.Batch).WithMany(p => p.StudentBatches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentBatches_Batches");

            entity.HasOne(d => d.Section).WithMany(p => p.StudentBatches).HasConstraintName("FK_StudentBatches_BatchSections");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentBatches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentBatches_Students");

            entity.HasOne(d => d.StudentStatuse).WithMany(p => p.StudentBatches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentBatches_StudentStatuses");
        });

        modelBuilder.Entity<StudentDocument>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Document).WithMany(p => p.StudentDocuments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentDocuments_Documents");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentDocuments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentDocuments_Students");
        });

        modelBuilder.Entity<StudentGrade>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.StudentGrades)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentGrade_Users");

            entity.HasOne(d => d.Semester).WithMany(p => p.StudentGrades)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentGrade_Semesters");

            entity.HasOne(d => d.StudentBatch).WithMany(p => p.StudentGrades)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentGrade_StudentBatches");

            entity.HasOne(d => d.Subject).WithMany(p => p.StudentGrades)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentGrade_Subjects");
        });

        modelBuilder.Entity<StudentMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StudentM__3214EC0799246CAF");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<StudentImage>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Student).WithMany(p => p.StudentImages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentImages_Students");
        });

        modelBuilder.Entity<StudentPayment>(entity =>
        {
            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.StudentPayments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Users");

            entity.HasOne(d => d.BankAccount).WithMany(p => p.StudentPayments).HasConstraintName("FK_StudentPayments_BankAccounts");

            entity.HasOne(d => d.PaymentMode).WithMany(p => p.StudentPayments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentPayments_PaymentModes");

            entity.HasOne(d => d.StudentBatch).WithMany(p => p.StudentPayments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentPayments_StudentBatches");
        });

        modelBuilder.Entity<StudentPaymentApproval>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.StudentPaymentApprovals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentPaymentApprovals_Employees");

            entity.HasOne(d => d.StudentPament).WithMany(p => p.StudentPaymentApprovals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentPaymentApprovals_StudentPaymentApprovals");
        });

        modelBuilder.Entity<StudentRequiredFee>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.StudentRequiredFees)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentRequiredFees_Employees");

            entity.HasOne(d => d.StudentBatch).WithMany(p => p.StudentRequiredFees)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentRequiredFees_BankAccounts");
        });

        modelBuilder.Entity<StudentScholarship>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ScholarshipType).WithMany(p => p.StudentScholarships)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentScholarships_ScholarshipTypes");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentScholarships)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentScholarships_Students");
        });

        modelBuilder.Entity<StudentSemesterMark>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_StudentSemesterMark");

            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AcademicStatus).WithMany(p => p.StudentSemesterMarks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentSemesterMarks_AcademicStatuses");

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.StudentSemesterMarks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentSemesterMarks_Users");

            entity.HasOne(d => d.Semester).WithMany(p => p.StudentSemesterMarks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentSemesterMarks_Semesters");

            entity.HasOne(d => d.StudentBatch).WithMany(p => p.StudentSemesterMarks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentSemesterMark_StudentBatches");
        });

        modelBuilder.Entity<StudentSponsor>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Sponsor).WithMany(p => p.StudentSponsors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentSponsors_Sponsors");

            entity.HasOne(d => d.StudentScholarship).WithMany(p => p.StudentSponsors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentSponsors_StudentScholarships");
        });

        modelBuilder.Entity<StudentTraining>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StudentT__3214EC077E8081C2");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RegisteredDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<StudentStatus>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<StudentYearMark>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_StudentYearMark");

            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.AcademicStatus).WithMany(p => p.StudentYearMarks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentYearMarks_AcademicStatuses");

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.StudentYearMarks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentYearMarks_Users");

            entity.HasOne(d => d.StudentBatch).WithMany(p => p.StudentYearMarks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentYearMark_StudentBatches");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Category).WithMany(p => p.Subjects)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Subjects_SubjectCategories");

            entity.HasOne(d => d.GradeLevel).WithMany(p => p.Subjects)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Subjects_GradeLevels");

            entity.HasOne(d => d.Stream).WithMany(p => p.Subjects)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Subjects_Streams");
        });

        modelBuilder.Entity<SubjectCategory>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Title>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Training>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.FailureCount).HasDefaultValue(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Use2Fa).HasDefaultValue(true);

            entity.HasOne(d => d.DefaultLanguage).WithMany(p => p.Users).HasConstraintName("FK_Users_Languages");

            entity.HasOne(d => d.Employee).WithMany(p => p.Users)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Employees");
        });

        modelBuilder.Entity<UserEmail>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.User).WithMany(p => p.UserEmails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserEmails_Users");
        });

        modelBuilder.Entity<UserLogon>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.User).WithMany(p => p.UserLogons)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserLogons_Users");
        });

        modelBuilder.Entity<UserPassword>(entity =>
        {
            entity.HasOne(d => d.User).WithMany(p => p.UserPasswords)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserPasswords_Users");
        });

        modelBuilder.Entity<UserPasswordReset>(entity =>
        {
            entity.HasOne(d => d.User).WithMany(p => p.UserPasswordResets)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserPasswordResets_Users");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserRoles_Roles");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserRoles_Users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
