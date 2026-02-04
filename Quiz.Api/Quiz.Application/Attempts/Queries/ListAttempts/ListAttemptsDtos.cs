namespace Quiz.Application.Attempts.Queries.ListAttempts;

public sealed class AttemptListItemDto
{
    public Guid attempt_id { get; init; }
    public Guid exam_version_id { get; init; }
    public string full_name { get; init; } = "";
    public int total_questions { get; init; }
    public int total_score { get; init; }
    public DateTime started_at { get; init; }
    public DateTime? submitted_at { get; init; }
}