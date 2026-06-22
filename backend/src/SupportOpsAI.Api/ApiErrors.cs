using SupportOpsAI.Contracts;

namespace SupportOpsAI.Api;

public static class ApiErrors
{
    public const string ValidationError = "VALIDATION_ERROR";
    public const string NotFound = "NOT_FOUND";
    public const string ImportFailed = "IMPORT_FAILED";
    public const string AiProviderError = "AI_PROVIDER_ERROR";
    public const string SecurityError = "SECURITY_ERROR";
    public const string InternalError = "INTERNAL_ERROR";

    public static WebApplication UseSupportOpsApiErrors(this WebApplication app)
    {
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(
                    Create(InternalError, "An unexpected error occurred."),
                    context.RequestAborted);
            });
        });

        return app;
    }

    public static IResult Validation(params string[] details)
    {
        return Validation((IReadOnlyList<string>)details);
    }

    public static IResult Validation(IReadOnlyList<string> details)
    {
        return Results.BadRequest(Create(ValidationError, "The request was invalid.", details));
    }

    public static IResult ResourceNotFound(string message)
    {
        return Results.Json(
            Create(NotFound, message),
            statusCode: StatusCodes.Status404NotFound);
    }

    public static IResult ImportFailedResult()
    {
        return Results.BadRequest(Create(ImportFailed, "Ticket import failed."));
    }

    public static IResult AiProviderFailed()
    {
        return Results.Json(
            Create(AiProviderError, "AI provider failed or returned unusable output."),
            statusCode: StatusCodes.Status502BadGateway);
    }

    public static IResult SecurityFailed()
    {
        return Results.BadRequest(Create(SecurityError, "Redaction or safety operation failed."));
    }

    private static ApiErrorEnvelope Create(
        string code,
        string message,
        IReadOnlyList<string>? details = null)
    {
        return new ApiErrorEnvelope(new ApiErrorResponse(
            Code: code,
            Message: message,
            Details: details ?? Array.Empty<string>()));
    }
}
