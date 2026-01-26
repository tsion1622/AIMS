namespace AIMS.Utilities;
public enum menuTypes
{
    General = 1,
    //Batch = 2,
    Student = 2,
    Employee= 1002,
    Allocation = 1003,
    //AcademicProgram= 6
}

public enum documentType
{
    Vehicle = 1,
    Center = 2
}

public enum dataMigrationType
{
    Vehicle = 1,
    Driver=2,
    Center = 3
}

public enum Gander
{
    Male = 1,
    Female = 2
}

public enum paymentMode
{
    CBEBirr = 1,
    telebirr = 2,
}
public enum paymentForm
{
    Single = 1,
    PerCreditHour = 2,
    PerMonth = 3,
    Penalty = 4,
    Discount = 5
}
public enum hourType
{
    LectureHour = 1,
    TutorHour = 2,
    LabHour = 3
}

public enum paymentRateType
{
    Normal = 1,
    LanguageCourse = 2
}

public enum studentStatusType
{
    Pending = 1,
    Registered = 2,
    Withdrawal = 3,
    Dropout = 4,
    Readmission = 1005,
    Transfer = 1006,
    Ready_For_Placement = 1007
}

public enum tutionMode
{
    CostSharing = 1,
    SelfSponsored = 2,
}
public enum courseStatus 
{
    Registered=1,
    Reregistered = 2,
    Added = 3,
    Dropped = 4,
    Confirmed = 5,
    RConfirmed = 6,
    Repeated = 7,
    Transfer = 8,
    Exempted = 9,
    PendingforPayment = 10,
}

public enum gradeStatus
{
    Registered = 1,
    Reregistered = 2,
    Added = 3,
    Dropped = 4,
    Confirmed = 5,
    Rconfirmed = 6,
    Repeated = 7,
    Transfer = 8,
    Exempted = 9
}

public enum resourceType
{
    Image = 1,
    Video = 2,
    Document = 3,
    Audio = 4,
    Link = 5
}

public enum contentType
{
    Text = 1,
    HTML = 2,
    Image = 3,
    File = 4,
    Video = 5
   
}
public enum approvalStatus
{
    Pending = 1,
    Accepted = 2,
    Rejected = 3
   
}