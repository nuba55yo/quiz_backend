using Microsoft.EntityFrameworkCore;
using Quiz.Application.Common.Interfaces.Persistence;
using Quiz.Application.Exams.Queries.GetExam;
using Quiz.Infrastructure.Persistence;

public sealed class ExamReadRepository : IExamReadRepository
{
    private readonly QuizDbContext _db;

    public ExamReadRepository(QuizDbContext db)
    {
        _db = db;
    }

    public async Task<GetExamDto?> GetExamAsync(Guid examId, CancellationToken ct)
    {
        var version = await _db.exam_versions
            .AsNoTracking()
            .Where(v => v.exam_id == examId && v.status == "Active")
            .Select(v => new
            {
                v.exam_version_id,
                v.exam_id
            })
            .FirstOrDefaultAsync(ct);

        if (version is null)
            return null;

        var questions = await _db.questions
            .AsNoTracking()
            .Where(q => q.exam_version_id == version.exam_version_id)
            .OrderBy(q => q.question_no)
            .Select(q => new QuestionDto
            {
                QuestionId = q.question_id,
                No = q.question_no,
                Text = q.question_text
            })
            .ToListAsync(ct);

        if (questions.Count() == 0)
            return null;

        var questionIds = questions
            .Select(q => q.QuestionId)
            .ToArray();

        var options = await _db.options
            .AsNoTracking()
            .Where(o => questionIds.Contains(o.question_id))
            .OrderBy(o => o.question_id)
            .ThenBy(o => o.option_no)
            .Select(o => new
            {
                o.question_id,
                Option = new OptionDto
                {
                    OptionId = o.option_id,
                    No = o.option_no,
                    Text = o.option_text
                }
            })
            .ToListAsync(ct);

        var optionLookup = options
            .GroupBy(x => x.question_id)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.Option).ToList());

        foreach (var q in questions)
        {
            q.Options = optionLookup.TryGetValue(q.QuestionId, out var list)
                ? list
                : new List<OptionDto>();
        }

        var title = await _db.exams
            .AsNoTracking()
            .Where(e => e.exam_id == examId)
            .Select(e => e.title)
            .FirstOrDefaultAsync(ct) ?? "";

        return new GetExamDto
        {
            ExamId = version.exam_id,
            ExamVersionId = version.exam_version_id,
            Title = title,
            TotalQuestions = questions.Count,
            Questions = questions
        };
    }
}
