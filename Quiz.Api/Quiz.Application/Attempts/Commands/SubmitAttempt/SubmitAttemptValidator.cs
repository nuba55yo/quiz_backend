using FluentValidation;

namespace Quiz.Application.Attempts.Commands.SubmitAttempt;

public sealed class SubmitAttemptValidator : AbstractValidator<SubmitAttemptCommand>
{
    public SubmitAttemptValidator()
    {
        RuleFor(x => x.exam_id).NotEmpty();

        RuleFor(x => x.request.full_name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.request.answers)
            .NotNull()
            .Must(a => a.Count > 0).WithMessage("answers is required.");

        RuleForEach(x => x.request.answers).ChildRules(a =>
        {
            a.RuleFor(x => x.question_id).NotEmpty();
            a.RuleFor(x => x.option_id).NotEmpty();
        });

        RuleFor(x => x.request.answers)
            .Must(a => a.Select(x => x.question_id).Distinct().Count() == a.Count)
            .WithMessage("Duplicate question_id in answers.");
    }
}
