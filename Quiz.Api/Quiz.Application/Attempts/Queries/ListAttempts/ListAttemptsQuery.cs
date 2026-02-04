using MediatR;
using Quiz.Application.Common.Paging;
using Quiz.Application.Common.Result;

namespace Quiz.Application.Attempts.Queries.ListAttempts;

public sealed class ListAttemptsQuery : IRequest<Result<PagedResponse<AttemptListItemDto>>>
{
    public required Guid exam_id { get; init; }
    public int page { get; init; } = 1;
    public int page_size { get; init; } = 20;
    public string? full_name { get; init; } 
}
