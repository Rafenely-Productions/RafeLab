namespace RafeLab.Core.Common;

/// <summary>
/// Represents a structured domain or application error with a stable machine-readable code and message.
/// </summary>
/// <param name="Code">The stable, dot-delimited error code (for example, <c>BuildInfo.UnknownChannel</c>).</param>
/// <param name="Message">The human-readable description explaining why the operation failed.</param>
public sealed record ResultError(string Code, string Message)
{
    /// <summary>
    /// Sentinel value representing the absence of an error on a successful <see cref="Result"/>.
    /// </summary>
    public static readonly ResultError None = new(string.Empty, string.Empty);

    /// <summary>
    /// Gets a value indicating whether this instance represents <see cref="None"/>.
    /// </summary>
    public bool IsNone => string.IsNullOrEmpty(Code) && string.IsNullOrEmpty(Message);
}
