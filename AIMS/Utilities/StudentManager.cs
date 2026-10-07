using AIMS.Utilities;
using ExcelDataReader;
using Newtonsoft.Json;
using System.Data;

namespace AIMS.Models
{
    public class StudentManager
    {
        private readonly AIMSContext _context;
        private readonly IHttpContextAccessor _httpContext;
        private readonly CurrentUser _currentUser;

        public StudentManager(AIMSContext context, IHttpContextAccessor httpContext, CurrentUser currentUser)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _httpContext = httpContext ?? throw new ArgumentNullException(nameof(httpContext));
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        }


        public IEnumerable<ImportErrorViewModel> ImportStudents(string fileLocation, int batchId, int? sectionId)
        {
            var errorList = new List<ImportErrorViewModel>();

            using var stream = File.Open(fileLocation, FileMode.Open, FileAccess.Read);
            using var excelReader = fileLocation.ToLower().EndsWith(".xls")
                ? ExcelReaderFactory.CreateBinaryReader(stream)
                : ExcelReaderFactory.CreateOpenXmlReader(stream);

            var conf = new ExcelDataSetConfiguration
            {
                ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
            };

            var result = excelReader.AsDataSet(conf);
            var table = result.Tables[0];

            string[] requiredColumns = { "IdNumber", "FirstName", "MiddleName", "LastName", "Sex", "Nationality" };
            if (requiredColumns.Any(col => !table.Columns.Contains(col)))
            {
                errorList.Add(new ImportErrorViewModel
                {
                    Title = "Invalid Format",
                    Description = $"Missing required columns: {string.Join(", ", requiredColumns)}",
                    IsSuccess=false
                });
                return errorList;
            }

            foreach (DataRow row in table.Rows)
            {
                try
                {
                    string idNumber = row["IdNumber"].ToString().Trim();
                    string firstName = row["FirstName"].ToString().Trim().ToUpperInvariant();
                    string middleName = row["MiddleName"].ToString().Trim().ToUpperInvariant();
                    string lastName = row["LastName"].ToString().Trim().ToUpperInvariant();
                    string sex = row["Sex"].ToString().ToLower().Trim().StartsWith("m") ? "Male" : "Female";
                    string nationality = row["Nationality"].ToString().Trim();

                    if (string.IsNullOrEmpty(idNumber) || string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(middleName))
                    {
                        errorList.Add(new ImportErrorViewModel
                        {
                            Title = "Required fields are missing",
                            Description = "The excel should contain all required fields.(IdNumber,FirstName,MiddleName,LastName,Sex and Nationality )"
                        });
                        continue;
                    }

                    if (IsStudentIdExist(idNumber))
                    {
                        errorList.Add(new ImportErrorViewModel
                        {
                            Title = "ID Number already exists",
                            Description = $"Student with ID Number {idNumber} already exists in the database",
                            IsSuccess = false
                        });
                        continue;
                    }

                    if (IsStudentExist(firstName, middleName, lastName))
                    {
                        errorList.Add(new ImportErrorViewModel
                        {
                            Title = "Student full name already exists.",
                            Description = $"Student Full Name {firstName} {middleName} {lastName} already exists.",
                            IsSuccess = false
                        });
                        continue;
                    }

                    SaveStudent(idNumber, firstName, middleName, lastName, sex, nationality, batchId, sectionId);
                }
                catch (Exception ex)
                {
                    errorList.Add(new ImportErrorViewModel
                    {
                        Title = row[0].ToString().Trim(),
                        Description = ex.Message,
                        IsSuccess = false
                    });
                }
            }
            return errorList;
        }

        private int GetSexId(string name) =>
            _context.Sexes.FirstOrDefault(x => x.Name.ToLower().Trim()==name.Trim().ToLower())?.Id ?? 1;

        private int GetCountryId(string name) =>
            _context.Countries.FirstOrDefault(x => x.Name.ToLower().Trim() == name.Trim().ToLower())?.Id ?? 1;

        public void SaveStudent(string idNumber, string firstName, string middleName, string lastName,
                                 string sex, string nationality, int batchId, int? sectionId)
        {
            var student = new Student
            {
                IdNumber = idNumber,
                FirstName = firstName,
                MiddleName = middleName,
                LastName = lastName,
                SexId = GetSexId(sex),
                NationalityId = GetCountryId(nationality),
                CreatedDate = DateOnly.FromDateTime(DateTime.Now),
                ActionBy = _currentUser.GetActionBy(),
                IsActive = true,
                IsDeleted = false
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            AddBatch(student.Id, batchId, sectionId);
        }

        public void AddBatch(int studentId, int batchId, int? sectionId)
        {
            var studentBatch = _context.StudentBatches
                .FirstOrDefault(x => x.StudentId == studentId && x.BatchId == batchId);

            if (studentBatch == null)
            {
                studentBatch = new StudentBatch
                {
                    StudentId = studentId,
                    BatchId = batchId,
                    SectionId = sectionId,
                    ActionBy = _currentUser.GetActionBy(),
                    StudentStatuseId = 1,
                    IsActive = true,
                    IsDeleted = false
                };
                _context.StudentBatches.Add(studentBatch);
            }
            else
            {
                studentBatch.IsActive = true;
                studentBatch.IsDeleted = false;
                _context.StudentBatches.Update(studentBatch);
            }
            _context.SaveChanges();
        }

        public bool IsStudentIdExist(string idNumber)
        {
            if (string.IsNullOrWhiteSpace(idNumber))
                return false;

            idNumber = idNumber.Trim().ToLower();
            return _context.Students.Any(x =>
                x.IdNumber != null &&
                x.IdNumber.Trim().ToLower() == idNumber &&
                !x.IsDeleted);
        }

        public bool IsStudentExist(string firstName, string middleName, string lastName)
        {
            firstName = (firstName ?? "").Trim().ToLower();
            middleName = (middleName ?? "").Trim().ToLower();
            lastName = (lastName ?? "").Trim().ToLower();

            return _context.Students.Any(x =>
                x.FirstName != null && x.FirstName.Trim().ToLower() == firstName &&
                x.MiddleName != null && x.MiddleName.Trim().ToLower() == middleName &&
                (lastName == "" ? (x.LastName == null || x.LastName == "") : x.LastName != null && x.LastName.Trim().ToLower() == lastName) &&
                !x.IsDeleted);
        }

        public bool IsStudentIdExist(int id, string idNumber)
        {
            if (string.IsNullOrWhiteSpace(idNumber))
                return false;

            idNumber = idNumber.Trim().ToLower();
            return _context.Students.Any(x =>
                x.Id != id &&
                x.IdNumber != null &&
                x.IdNumber.Trim().ToLower() == idNumber &&
                !x.IsDeleted);
        }

        public bool IsStudentExist(int id, string firstName, string middleName, string lastName)
        {
            firstName = (firstName ?? "").Trim().ToLower();
            middleName = (middleName ?? "").Trim().ToLower();
            lastName = (lastName ?? "").Trim().ToLower();

            return _context.Students.Any(x =>
                x.Id != id &&
                x.FirstName != null && x.FirstName.Trim().ToLower() == firstName &&
                x.MiddleName != null && x.MiddleName.Trim().ToLower() == middleName &&
                (lastName == "" ? (x.LastName == null || x.LastName == "") : x.LastName != null && x.LastName.Trim().ToLower() == lastName) &&
                !x.IsDeleted);
        }
    }

}