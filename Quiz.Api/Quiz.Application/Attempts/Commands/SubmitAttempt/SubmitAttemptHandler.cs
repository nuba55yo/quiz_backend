using MediatR;
using Quiz.Application.Common.Interfaces.Persistence;
using Quiz.Application.Common.Result;

namespace Quiz.Application.Attempts.Commands.SubmitAttempt;

public sealed class SubmitAttemptHandler : IRequestHandler<SubmitAttemptCommand, Result<SubmitAttemptResultDto>>
{
    private readonly IAttemptWriteRepository _repo;

    public SubmitAttemptHandler(IAttemptWriteRepository repo) => _repo = repo;

    public async Task<Result<SubmitAttemptResultDto>> Handle(SubmitAttemptCommand cmd, CancellationToken ct)
    {
        var res = await _repo.SubmitAttemptAsync(cmd.exam_id, cmd.request, ct);
        return res is null
            ? Result<SubmitAttemptResultDto>.Fail("Submit failed (exam not found / invalid answers).")
            : Result<SubmitAttemptResultDto>.Ok(res);
    }
}
