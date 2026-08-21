namespace Api.Middlewares;

/// <summary>
/// Declares the HTTP status code the <see cref="ResultFilter"/> must use when the annotated action's result
/// succeeds, overriding the default <c>200</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class ResultStatusAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ResultStatusAttribute"/> class.
    /// </summary>
    /// <param name="statusCode">The HTTP status code returned when the action's result succeeds.</param>
    public ResultStatusAttribute(int statusCode)
    {
        StatusCode = statusCode;
    }

    /// <summary>
    /// The HTTP status code returned when the action's result succeeds.
    /// </summary>
    public int StatusCode { get; }
}
