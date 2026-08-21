using FluentResults;

namespace Application.Errors;

/// <summary>
/// Error returned when a requested resource could not be found by its identifier.
/// </summary>
public class NotFoundError : Error
{
    public NotFoundError(object id)
        : base($"Resource with id '{id}' was not found.")
    {
        Id = id;
        WithMetadata("Id", id);
    }

    public object Id { get; }
}
