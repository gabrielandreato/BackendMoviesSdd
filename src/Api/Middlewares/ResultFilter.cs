using System.Reflection;
using Application.Errors;
using FluentResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Middlewares;

/// <summary>
/// Converts the FluentResults <see cref="Result"/> or <see cref="Result{T}"/> returned by an action into the
/// corresponding HTTP response: success maps to <c>200</c> unless overridden by <see cref="ResultStatusAttribute"/>,
/// a <see cref="NotFoundError"/> maps to <c>404</c>, and any other failure maps to <c>400</c>.
/// </summary>
public class ResultFilter : IResultFilter
{
    /// <summary>
    /// Inspects the value returned by the action and replaces it with the HTTP response that represents it.
    /// </summary>
    /// <param name="context">The context of the result being executed.</param>
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ObjectResult { Value: IResultBase result } objectResult)
        {
            return;
        }

        context.Result = result.IsFailed
            ? BuildFailureResult(result)
            : BuildSuccessResult(context, objectResult);
    }

    /// <summary>
    /// No action is taken after the result has executed.
    /// </summary>
    /// <param name="context">The context of the result that executed.</param>
    public void OnResultExecuted(ResultExecutedContext context)
    {
    }

    private static IActionResult BuildSuccessResult(ResultExecutingContext context, ObjectResult objectResult)
    {
        var statusCode = ResolveSuccessStatusCode(context);

        if (statusCode == StatusCodes.Status204NoContent)
        {
            return new StatusCodeResult(statusCode);
        }

        var value = GetSuccessValue(objectResult.Value!);

        return value is null
            ? new StatusCodeResult(statusCode)
            : new ObjectResult(value) { StatusCode = statusCode };
    }

    private static object? GetSuccessValue(object result)
    {
        var valueProperty = result.GetType().GetProperty("Value", BindingFlags.Public | BindingFlags.Instance);
        return valueProperty?.GetValue(result);
    }

    private static int ResolveSuccessStatusCode(ResultExecutingContext context)
    {
        var attribute = context.ActionDescriptor.EndpointMetadata
            .OfType<ResultStatusAttribute>()
            .FirstOrDefault();

        return attribute?.StatusCode ?? StatusCodes.Status200OK;
    }

    private static ObjectResult BuildFailureResult(IResultBase result)
    {
        var statusCode = result.Errors.Any(error => error is NotFoundError)
            ? StatusCodes.Status404NotFound
            : StatusCodes.Status400BadRequest;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = statusCode == StatusCodes.Status404NotFound ? "Not Found" : "Bad Request",
            Detail = string.Join(" ", result.Errors.Select(error => error.Message)),
        };

        return new ObjectResult(problemDetails) { StatusCode = statusCode };
    }
}
