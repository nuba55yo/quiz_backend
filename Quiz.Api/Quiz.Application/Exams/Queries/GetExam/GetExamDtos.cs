namespace Quiz.Application.Exams.Queries.GetExam;

public sealed class GetExamDto
{
    public Guid ExamId { get; init; }
    public Guid ExamVersionId { get; init; }
    public string Title { get; init; } = "";
    public int TotalQuestions { get; init; }
    public List<QuestionDto> Questions { get; init; } = new();
}

public sealed class QuestionDto
{
    public Guid QuestionId { get; init; }
    public int No { get; init; }
    public string Text { get; init; } = "";
    public List<OptionDto> Options { get; set; } = new();
}

public sealed class OptionDto
{
    public Guid OptionId { get; init; }
    public int No { get; init; }
    public string Text { get; init; } = "";
}
