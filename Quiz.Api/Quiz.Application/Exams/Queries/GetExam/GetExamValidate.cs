using FluentValidation;

namespace Quiz.Application.Exams.Queries.GetExam;

public sealed class GetExamValidator : AbstractValidator<GetExamQuery>
{
    public GetExamValidator()
    {
        RuleFor(x => x.ExamId).NotEmpty();
    }
}
