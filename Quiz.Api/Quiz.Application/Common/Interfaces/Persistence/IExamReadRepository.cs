using Quiz.Application.Exams.Queries.GetExam;

namespace Quiz.Application.Common.Interfaces.Persistence;

public interface IExamReadRepository
{
    Task<GetExamDto?> GetExamAsync(Guid examId, CancellationToken ct);
}
