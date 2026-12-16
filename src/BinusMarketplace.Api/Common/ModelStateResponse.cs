using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Common;

public static class ModelStateResponse
{
    public static IActionResult Create(ActionContext context)
    {
        var errors = context.ModelState
            .Where(e => e.Value is { Errors.Count: > 0 })
            .ToDictionary(
                e => e.Key,
                e => e.Value!.Errors
                    .Select(x => string.IsNullOrWhiteSpace(x.ErrorMessage) ? "Nilai tidak valid" : x.ErrorMessage)
                    .ToArray());

        var first = errors.Values.FirstOrDefault()?.FirstOrDefault() ?? "Data tidak valid";
        return new BadRequestObjectResult(ApiProblem.CreateValidation(context.HttpContext, errors, first));
    }
}
