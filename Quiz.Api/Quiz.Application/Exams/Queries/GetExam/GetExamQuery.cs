using MediatR;
using Quiz.Application.Common.Result;

namespace Quiz.Application.Exams.Queries.GetExam;

public sealed class GetExamQuery : IRequest<Result<GetExamDto>>
{
    public GetExamQuery(Guid examId) => ExamId = examId;
    public Guid ExamId { get; }
}
