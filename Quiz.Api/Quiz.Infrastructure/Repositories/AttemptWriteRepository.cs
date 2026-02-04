using System.Threading;
using Microsoft.EntityFrameworkCore;
using Quiz.Application.Attempts.Commands.SubmitAttempt;
using Quiz.Application.Common.Interfaces.Persistence;
using Quiz.Application.Common.Result;
using Quiz.Infrastructure.Persistence;
using Quiz.Infrastructure.Persistence.Entities;

namespace Quiz.Infrastructure.Repositories;

public sealed class AttemptWriteRepository : IAttemptWriteRepository
{
    private readonly QuizDbContext _db;

    public AttemptWriteRepository(QuizDbContext db) => _db = db;

    public async Task<SubmitAttemptResultDto?> SubmitAttemptAsync(Guid examId, SubmitAttemptRequest request, CancellationToken ct)
    {

        var version = await _db.exam_versions
            .AsNoTracking()
            .Where(v => v.exam_id == examId && v.status == "Active")
            .Select(v => new { v.exam_version_id, v.exam_id })
            .FirstOrDefaultAsync(ct);

        if (version is null) return null;

        var key = await _db.options
            .AsNoTracking()
            .Join(_db.questions.AsNoTracking(),
                o => o.question_id,
                q => q.question_id,
                (o, q) => new { q.exam_version_id, q.question_id, o.option_id, o.is_correct })
            .Where(x => x.exam_version_id == version.exam_version_id && x.is_correct == true)
            .ToDictionaryAsync(x => x.question_id, x => x.option_id, ct);

        if (key.Count == 0) return null;

        var answerQids = request.answers.Select(a => a.question_id).ToArray();
        var existingQids = await _db.questions
            .AsNoTracking()
            .Where(q => q.exam_version_id == version.exam_version_id && answerQids.Contains(q.question_id))
            .Select(q => q.question_id)
            .ToListAsync(ct);

        if (existingQids.Count != answerQids.Distinct().Count())
            return null;

        var totalQuestions = key.Count;
        var score = 0;

        foreach (var ans in request.answers)
        {
            if (key.TryGetValue(ans.question_id, out var correctOptionId) && ans.option_id == correctOptionId)
                score++;
        }
        var now = DateTime.UtcNow;

        var result = new SubmitAttemptResultDto();

        var strategy = _db.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var attemptId = Guid.NewGuid();

                var attempt = new attempt
                {
                    attempt_id = attemptId,
                    exam_version_id = version.exam_version_id,
                    full_name = request.full_name,
                    total_questions = totalQuestions,
                    total_score = score,
                    started_at = now,
                    submitted_at = now
                };
                _db.attempts.Add(attempt);

                var attemptAnswers = request.answers.Select(a => new attempt_answer
                {
                    attempt_answer_id = Guid.NewGuid(),
                    attempt_id = attemptId,
                    question_id = a.question_id,
                    selected_option_id = a.option_id,
                    is_correct = key.TryGetValue(a.question_id, out var correct) && a.option_id == correct
                }).ToList();

                _db.attempt_answers.AddRange(attemptAnswers);

                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
                return new SubmitAttemptResultDto()
                {
                    attempt_id = attemptId,
                    exam_version_id = version.exam_version_id,
                    full_name = request.full_name,
                    total_questions = totalQuestions,
                    total_score = score,
                    started_at = now,
                    submitted_at = now
                };
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        });
    }
}
