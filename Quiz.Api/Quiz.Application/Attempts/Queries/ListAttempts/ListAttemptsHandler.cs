using MediatR;
using Quiz.Application.Common.Interfaces.Persistence;
using Quiz.Application.Common.Paging;
using Quiz.Application.Common.Result;

namespace Quiz.Application.Attempts.Queries.ListAttempts;

public sealed class ListAttemptsHandler : IRequestHandler<ListAttemptsQuery, Result<PagedResponse<AttemptListItemDto>>>
{
    private readonly IAttemptListRepository _repo;
    public ListAttemptsHandler(IAttemptListRepository repo) => _repo = repo;

    public async Task<Result<PagedResponse<AttemptListItemDto>>> Handle(ListAttemptsQuery q, CancellationToken ct)
    {
        var page = q.page < 1 ? 1 : q.page;
        var size = q.page_size is < 1 or > 200 ? 20 : q.page_size;

        var res = await _repo.ListAttemptsAsync(q.exam_id, page, size, q.full_name, ct);
        return Result<PagedResponse<AttemptListItemDto>>.Ok(res);
    }
}
