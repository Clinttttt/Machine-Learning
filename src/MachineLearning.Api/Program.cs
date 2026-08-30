using MachineLearning.Api.Features.Detector;
using MachineLearning.Api.Shared.Extensions;
using MachineLearning.Api.Shared.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddDetector(builder.Configuration, builder.Environment)
    .AddDefaultCors(builder.Configuration)
    .AddOpenApi()
    .AddProblemDetails()
    .AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors(CorsServices.PolicyName);

app.MapHealthChecks("/health");
app.MapDetector();

app.Run();
