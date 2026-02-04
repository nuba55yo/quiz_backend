using MediatR;
using Quiz.Application.Common.Interfaces.Persistence;
using Quiz.Application.Common.Result;

namespace Quiz.Application.Exams.Queries.GetExam;

public sealed class GetExamHandler : IRequestHandler<GetExamQuery, Result<GetExamDto>>
{
    private readonly IExamReadRepository _repo;

    public GetExamHandler(IExamReadRepository repo) => _repo = repo;

    public async Task<Result<GetExamDto>> Handle(GetExamQuery request, CancellationToken ct)
    {
        var dto = await _repo.GetExamAsync(request.ExamId, ct);
        return dto is null
            ? Result<GetExamDto>.Fail("Exam not found or no active version.")
            : Result<GetExamDto>.Ok(dto);
    }
}
