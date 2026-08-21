using System.Text;
using Api.Middlewares;
using Microsoft.AspNetCore.Http;

namespace Integration.Tests.Middlewares;

public class ExceptionHandlingMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WhenNextDelegateThrows_ReturnsInternalServerErrorWithoutExceptionDetails()
    {
        const string exceptionMessage = "boom - sensitive database connection detail";
        var middleware = new ExceptionHandlingMiddleware(_ => throw new InvalidOperationException(exceptionMessage));

        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var body = await new StreamReader(context.Response.Body, Encoding.UTF8).ReadToEndAsync();

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.DoesNotContain(exceptionMessage, body);
        Assert.DoesNotContain("InvalidOperationException", body);
        Assert.DoesNotContain("StackTrace", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(nameof(ExceptionHandlingMiddleware), body);
    }
}
