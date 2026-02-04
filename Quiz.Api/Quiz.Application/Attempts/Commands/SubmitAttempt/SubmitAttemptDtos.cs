namespace Quiz.Application.Attempts.Commands.SubmitAttempt;

public sealed class SubmitAttemptRequest
{
    public string full_name { get; init; } = "";
    public List<SubmitAnswerItem> answers { get; init; } = new();
}

public sealed class SubmitAnswerItem
{
    public Guid question_id { get; init; }
    public Guid option_id { get; init; }
}

public sealed class SubmitAttemptResultDto
{
    public Guid attempt_id { get; init; }
    public Guid exam_version_id { get; init; }
    public string full_name { get; init; } = "";
    public int total_questions { get; init; }
    public int total_score { get; init; }
    public DateTime started_at { get; init; }
    public DateTime submitted_at { get; init; }
}
