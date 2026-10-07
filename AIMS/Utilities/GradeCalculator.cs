using AIMS.Models;

namespace AIMS.Utilities;

public static class GradeCalculator
{
    public const double PassingAverage = 50.0;

    public class SemesterSummary
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = "";
        public double TotalMark { get; set; }
        public double Average { get; set; }
        public bool HasGrades { get; set; }
        public int RankOfClass { get; set; }
        public int RankOfBatch { get; set; }
    }

    public class BatchGradeSummary
    {
        public int StudentBatchId { get; set; }
        public double YearTotalMark { get; set; }
        public double YearAverage { get; set; }
        public bool HasAnyGrades { get; set; }
        public bool IsComplete { get; set; }
        public int YearRankOfClass { get; set; }
        public int YearRankOfBatch { get; set; }
        public bool IsFailed => IsComplete && YearAverage < PassingAverage;
        public bool CanPromote => IsComplete && YearAverage >= PassingAverage;
        public string StatusName => !HasAnyGrades ? "Pending" : !IsComplete ? "Incomplete" : (IsFailed ? "Failed" : "Passed");
        public List<SemesterSummary> SemesterSummaries { get; set; } = new();

        public bool HasGrades => HasAnyGrades;
    }

    public static int GetActiveSubjectCount(IEnumerable<Subject> subjects)
        => subjects.Count(s => !s.IsDeleted && s.IsActive);

    public static double CalculateSemesterTotal(IEnumerable<StudentGrade> grades, int semesterId)
        => grades.Where(g => g.SemesterId == semesterId && !g.IsDeleted).Sum(g => g.Mark);

    public static double CalculateSemesterAverage(IEnumerable<StudentGrade> grades, int semesterId, int subjectCount)
    {
        if (subjectCount <= 0)
            return 0;

        return CalculateSemesterTotal(grades, semesterId) / subjectCount;
    }

    public static bool IsGradesComplete(
        IEnumerable<StudentGrade> grades,
        IEnumerable<Subject> subjectsForGradeLevel,
        IEnumerable<Semester> activeSemesters)
    {
        var subjectIds = subjectsForGradeLevel
            .Where(s => !s.IsDeleted && s.IsActive)
            .Select(s => s.Id)
            .ToList();
        var semesterIds = activeSemesters.Select(s => s.Id).ToList();

        if (subjectIds.Count == 0 || semesterIds.Count == 0)
            return false;

        foreach (var semesterId in semesterIds)
        {
            foreach (var subjectId in subjectIds)
            {
                if (!grades.Any(g => g.SemesterId == semesterId && g.SubjectId == subjectId && !g.IsDeleted))
                    return false;
            }
        }

        return true;
    }

    public static BatchGradeSummary CalculateBatchSummary(
        StudentBatch studentBatch,
        IEnumerable<Subject> subjectsForGradeLevel,
        IEnumerable<Semester> activeSemesters)
    {
        var grades = studentBatch.StudentGrades?.Where(g => !g.IsDeleted).ToList() ?? new List<StudentGrade>();
        var activeSubjects = subjectsForGradeLevel.Where(s => !s.IsDeleted && s.IsActive).ToList();
        var subjectCount = activeSubjects.Count;
        var semesterList = activeSemesters.OrderBy(s => s.Id).ToList();

        var semesterSummaries = semesterList.Select(sem =>
        {
            var hasGrades = grades.Any(g => g.SemesterId == sem.Id);
            return new SemesterSummary
            {
                SemesterId = sem.Id,
                SemesterName = sem.Name,
                TotalMark = CalculateSemesterTotal(grades, sem.Id),
                Average = CalculateSemesterAverage(grades, sem.Id, subjectCount),
                HasGrades = hasGrades
            };
        }).ToList();

        var hasAnyGrades = grades.Any();
        var isComplete = IsGradesComplete(grades, activeSubjects, semesterList);
        var yearAverage = semesterList.Count == 0
            ? 0
            : semesterSummaries.Sum(s => s.Average) / semesterList.Count;

        return new BatchGradeSummary
        {
            StudentBatchId = studentBatch.Id,
            YearTotalMark = semesterSummaries.Sum(s => s.TotalMark),
            YearAverage = yearAverage,
            HasAnyGrades = hasAnyGrades,
            IsComplete = isComplete,
            SemesterSummaries = semesterSummaries
        };
    }

    public static Dictionary<int, BatchGradeSummary> CalculateBatchRankings(
        IEnumerable<StudentBatch> studentBatches,
        IEnumerable<Subject> subjectsForGradeLevel,
        IEnumerable<Semester> activeSemesters)
    {
        var batches = studentBatches.Where(sb => !sb.IsDeleted).ToList();
        var summaries = batches.ToDictionary(
            sb => sb.Id,
            sb => CalculateBatchSummary(sb, subjectsForGradeLevel, activeSemesters));

        var semesterIds = activeSemesters.OrderBy(s => s.Id).Select(s => s.Id).ToList();

        foreach (var semesterId in semesterIds)
        {
            AssignSemesterRanks(batches, summaries, semesterId, byClass: false);
            AssignSemesterRanks(batches, summaries, semesterId, byClass: true);
        }

        AssignYearRanks(batches, summaries, byClass: false);
        AssignYearRanks(batches, summaries, byClass: true);

        return summaries;
    }

    private static void AssignSemesterRanks(
        List<StudentBatch> batches,
        Dictionary<int, BatchGradeSummary> summaries,
        int semesterId,
        bool byClass)
    {
        if (byClass)
        {
            foreach (var group in batches.GroupBy(sb => new { sb.BatchId, sb.SectionId }))
                ApplySemesterRankGroup(group, summaries, semesterId, assignClassRank: true);
        }
        else
        {
            foreach (var group in batches.GroupBy(sb => sb.BatchId))
                ApplySemesterRankGroup(group, summaries, semesterId, assignClassRank: false);
        }
    }

    private static void ApplySemesterRankGroup(
        IEnumerable<StudentBatch> group,
        Dictionary<int, BatchGradeSummary> summaries,
        int semesterId,
        bool assignClassRank)
    {
        var scored = group
            .Select(sb =>
            {
                var sem = summaries[sb.Id].SemesterSummaries.First(s => s.SemesterId == semesterId);
                return (sb.Id, sem.Average);
            })
            .ToList();

        ApplyRanking(scored, (id, rank) =>
        {
            var sem = summaries[id].SemesterSummaries.First(s => s.SemesterId == semesterId);
            if (assignClassRank)
                sem.RankOfClass = rank;
            else
                sem.RankOfBatch = rank;
        });
    }

    private static void AssignYearRanks(
        List<StudentBatch> batches,
        Dictionary<int, BatchGradeSummary> summaries,
        bool byClass)
    {
        if (byClass)
        {
            foreach (var group in batches.GroupBy(sb => new { sb.BatchId, sb.SectionId }))
                ApplyYearRankGroup(group, summaries, assignClassRank: true);
        }
        else
        {
            foreach (var group in batches.GroupBy(sb => sb.BatchId))
                ApplyYearRankGroup(group, summaries, assignClassRank: false);
        }
    }

    private static void ApplyYearRankGroup(
        IEnumerable<StudentBatch> group,
        Dictionary<int, BatchGradeSummary> summaries,
        bool assignClassRank)
    {
        var scored = group
            .Select(sb => (sb.Id, summaries[sb.Id].YearAverage))
            .ToList();

        ApplyRanking(scored, (id, rank) =>
        {
            if (assignClassRank)
                summaries[id].YearRankOfClass = rank;
            else
                summaries[id].YearRankOfBatch = rank;
        });
    }

    private static void ApplyRanking(
        List<(int Id, double Score)> items,
        Action<int, int> setRank)
    {
        var ordered = items.OrderByDescending(x => x.Score).ToList();
        var rankCounter = 1;
        var prevScore = double.MinValue;
        var displayRank = 1;

        foreach (var item in ordered)
        {
            if (item.Score != prevScore)
                displayRank = rankCounter;

            setRank(item.Id, displayRank);
            prevScore = item.Score;
            rankCounter++;
        }
    }
}
