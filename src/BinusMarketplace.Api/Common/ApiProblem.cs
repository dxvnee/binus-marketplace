using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace BinusMarketplace.Api.Common;

public static class ApiProblem
{
    public static ProblemDetails Create(HttpContext context, int status, string detail)
    {
        var problem = new ProblemDetails
        {
            Status = status,
            Title = ReasonPhrases.GetReasonPhrase(status),
            Detail = detail
        };
        problem.Extensions["traceId"] = context.TraceIdentifier;
        return problem;
    }

    public static ValidationProblemDetails CreateValidation(
        HttpContext context, IDictionary<string, string[]> errors, string detail)
    {
        var problem = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = ReasonPhrases.GetReasonPhrase(StatusCodes.Status400BadRequest),
            Detail = detail
        };
        problem.Extensions["traceId"] = context.TraceIdentifier;
        return problem;
    }
}
