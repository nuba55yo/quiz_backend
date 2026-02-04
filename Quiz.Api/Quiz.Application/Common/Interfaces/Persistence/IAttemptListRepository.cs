using Quiz.Application.Attempts.Queries.ListAttempts;
using Quiz.Application.Common.Paging;

namespace Quiz.Application.Common.Interfaces.Persistence;

public interface IAttemptListRepository
{
    Task<PagedResponse<AttemptListItemDto>> ListAttemptsAsync(
        Guid examId, int page, int pageSize, string? fullName, CancellationToken ct);
}
