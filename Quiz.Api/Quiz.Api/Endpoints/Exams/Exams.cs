using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Quiz.Application.Attempts.Commands.SubmitAttempt;
using Quiz.Application.Attempts.Queries.ListAttempts;
using Quiz.Application.Exams.Queries.GetExam;

namespace Quiz.Api.Endpoints.Exams;

public sealed class ExamEndpoints : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/exams").WithTags("Exams");

        group.MapGet("/{examId:guid}", GetExam);
        group.MapPost("/{examId:guid}/attempts", SubmitAttempt);
        group.MapGet("/{examId:guid}/attempts", ListAttempts);
    }

    private static async Task<IResult> GetExam(Guid examId, IMediator mediator, CancellationToken ct)
    {
        var res = await mediator.Send(new GetExamQuery(examId), ct);
        return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(res.Error);
    }

    private static async Task<IResult> SubmitAttempt(Guid examId, SubmitAttemptRequest body, IMediator mediator, CancellationToken ct)
    {
        var res = await mediator.Send(new SubmitAttemptCommand(examId, body), ct);
        return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(res.Error);
    }

    private static async Task<IResult> ListAttempts(
    Guid examId,
    int? page,
    int? page_size,
    string? full_name,
    IMediator mediator,
    CancellationToken ct)
    {
        var res = await mediator.Send(new ListAttemptsQuery
        {
            exam_id = examId,
            page = page ?? 1,
            page_size = page_size ?? 20,
            full_name = full_name
        }, ct);

        return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(res.Error);
    }
}
