using AIMS.Models;
using AIMS.Utilities;

namespace AIMS.ViewModels;

public class StudentTranscriptViewModel
{
    public Student Student { get; set; } = null!;
    public List<Semester> Semesters { get; set; } = new();
    public List<Subject> Subjects { get; set; } = new();
    public List<StudentBatch> StudentBatches { get; set; } = new();
    public Dictionary<int, GradeCalculator.BatchGradeSummary> BatchSummaries { get; set; } = new();
}
