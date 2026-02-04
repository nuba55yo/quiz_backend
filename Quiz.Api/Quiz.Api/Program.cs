using Quiz.Application;
using Quiz.Api.Endpoints;
using Quiz.Infrastructure;
using Quiz.Api.Middleware.RequestLog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddEndpoints();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCors(o =>
{
    o.AddDefaultPolicy(p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod());
});





builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

app.UseCors();

app.UseSwagger();
app.UseSwaggerUI();
app.UseMiddleware<RequestResponseLoggingMiddleware>();


app.MapGet("/health", () => "OK");

app.MapEndpoints();

app.Run();
