using Microsoft.EntityFrameworkCore;
using Quiz.Application.Attempts.Queries.ListAttempts;
using Quiz.Application.Common.Interfaces.Persistence;
using Quiz.Application.Common.Paging;
using Quiz.Infrastructure.Persistence;

namespace Quiz.Infrastructure.Repositories;

public sealed class AttemptListRepository : IAttemptListRepository
{
    private readonly QuizDbContext _db;
    public AttemptListRepository(QuizDbContext db) => _db = db;

    public async Task<PagedResponse<AttemptListItemDto>> ListAttemptsAsync(
        Guid examId, int page, int pageSize, string? fullName, CancellationToken ct)
    {
        var q = from a in _db.attempts.AsNoTracking()
                join v in _db.exam_versions.AsNoTracking() on a.exam_version_id equals v.exam_version_id
                where v.exam_id == examId
                select new { a, v };

        if (!string.IsNullOrWhiteSpace(fullName))
        {
            var term = fullName.Trim();
            q = q.Where(x => x.a.full_name.Contains(term));
        }

        var total = await q.LongCountAsync(ct);

        var items = await q
            .OrderByDescending(x => x.a.submitted_at ?? x.a.started_at)
            .ThenByDescending(x => x.a.attempt_id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AttemptListItemDto
            {
                attempt_id = x.a.attempt_id,
                exam_version_id = x.a.exam_version_id,
                full_name = x.a.full_name,
                total_questions = x.a.total_questions,
                total_score = x.a.total_score,
                started_at = x.a.started_at,
                submitted_at = x.a.submitted_at
            })
            .ToListAsync(ct);

        var totalPages = (long)Math.Ceiling(total / (double)pageSize);

        return new PagedResponse<AttemptListItemDto>
        {
            items = items,
            page = page,
            page_size = pageSize,
            total = total,
            total_pages = totalPages
        };
    }
}
