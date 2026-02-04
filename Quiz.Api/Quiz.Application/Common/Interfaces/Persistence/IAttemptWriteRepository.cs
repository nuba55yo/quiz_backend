using Quiz.Application.Attempts.Commands.SubmitAttempt;

namespace Quiz.Application.Common.Interfaces.Persistence;

public interface IAttemptWriteRepository
{
    Task<SubmitAttemptResultDto?> SubmitAttemptAsync(Guid examId, SubmitAttemptRequest request, CancellationToken ct);
}
