using MediatR;
using Quiz.Application.Common.Result;

namespace Quiz.Application.Attempts.Commands.SubmitAttempt;

public sealed class SubmitAttemptCommand : IRequest<Result<SubmitAttemptResultDto>>
{
    public SubmitAttemptCommand(Guid examId, SubmitAttemptRequest body)
    {
        exam_id = examId;
        request = body;
    }

    public Guid exam_id { get; }
    public SubmitAttemptRequest request { get; }
}
