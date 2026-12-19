namespace RafeLab.Core.Common;

/// <summary>
/// Represents the outcome of an operation that either succeeds or fails with a structured <see cref="ResultError"/>,
/// avoiding exceptions for expected business and validation flows.
/// </summary>
public class Result
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Result"/> class.
    /// </summary>
    /// <param name="isSuccess">Indicates whether the operation succeeded.</param>
    /// <param name="error">The structured error associated with a failure, or <see cref="ResultError.None"/> on success.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="isSuccess"/> and <paramref name="error"/> are inconsistent.
    /// </exception>
    protected Result(bool isSuccess, ResultError error)
    {
        ArgumentNullException.ThrowIfNull(error);

        if (isSuccess && !error.IsNone)
        {
            throw new ArgumentException("A successful result cannot carry an error.", nameof(error));
        }

        if (!isSuccess && string.IsNullOrWhiteSpace(error.Code))
        {
            throw new ArgumentException("A failed result must specify a non-empty error code.", nameof(error));
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets a value indicating whether the operation failed.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets the structured error when <see cref="IsFailure"/> is <see langword="true"/>,
    /// or <see cref="ResultError.None"/> when <see cref="IsSuccess"/> is <see langword="true"/>.
    /// </summary>
    public ResultError Error { get; }

    /// <summary>
    /// Creates a successful <see cref="Result"/> without a payload.
    /// </summary>
    /// <returns>A successful <see cref="Result"/>.</returns>
    public static Result Success() => new(true, ResultError.None);

    /// <summary>
    /// Creates a failed <see cref="Result"/> carrying the specified <paramref name="error"/>.
    /// </summary>
    /// <param name="error">The structured error describing the failure.</param>
    /// <returns>A failed <see cref="Result"/>.</returns>
    public static Result Failure(ResultError error) => new(false, error);

    /// <summary>
    /// Creates a failed <see cref="Result"/> from an error code and message.
    /// </summary>
    /// <param name="code">The machine-readable error code.</param>
    /// <param name="message">The human-readable failure description.</param>
    /// <returns>A failed <see cref="Result"/>.</returns>
    public static Result Failure(string code, string message) => new(false, new ResultError(code, message));

    /// <summary>
    /// Creates a successful <see cref="Result{T}"/> carrying <paramref name="value"/>.
    /// </summary>
    /// <typeparam name="T">The payload value type.</typeparam>
    /// <param name="value">The value produced by the successful operation.</param>
    /// <returns>A successful <see cref="Result{T}"/>.</returns>
    public static Result<T> Success<T>(T value) => new(value, true, ResultError.None);

    /// <summary>
    /// Creates a failed <see cref="Result{T}"/> carrying the specified <paramref name="error"/>.
    /// </summary>
    /// <typeparam name="T">The expected payload value type.</typeparam>
    /// <param name="error">The structured error describing the failure.</param>
    /// <returns>A failed <see cref="Result{T}"/>.</returns>
    public static Result<T> Failure<T>(ResultError error) => new(default, false, error);

    /// <summary>
    /// Creates a failed <see cref="Result{T}"/> from an error code and message.
    /// </summary>
    /// <typeparam name="T">The expected payload value type.</typeparam>
    /// <param name="code">The machine-readable error code.</param>
    /// <param name="message">The human-readable failure description.</param>
    /// <returns>A failed <see cref="Result{T}"/>.</returns>
    public static Result<T> Failure<T>(string code, string message) => new(default, false, new ResultError(code, message));

    /// <summary>
    /// Maps this result to a value by invoking either <paramref name="onSuccess"/> or <paramref name="onFailure"/>.
    /// </summary>
    /// <typeparam name="TResult">The projection result type.</typeparam>
    /// <param name="onSuccess">Callback invoked when <see cref="IsSuccess"/> is <see langword="true"/>.</param>
    /// <param name="onFailure">Callback invoked with <see cref="Error"/> when <see cref="IsFailure"/> is <see langword="true"/>.</param>
    /// <returns>The value returned by the matching callback.</returns>
    public TResult Match<TResult>(Func<TResult> onSuccess, Func<ResultError, TResult> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return IsSuccess ? onSuccess() : onFailure(Error);
    }
}

/// <summary>
/// Represents the outcome of an operation that produces a typed value on success or a structured <see cref="ResultError"/> on failure.
/// </summary>
/// <typeparam name="T">The payload value type.</typeparam>
public sealed class Result<T> : Result
{
    private readonly T? _value;

    /// <summary>
    /// Initializes a new instance of the <see cref="Result{T}"/> class.
    /// </summary>
    /// <param name="value">The payload value when <paramref name="isSuccess"/> is <see langword="true"/>.</param>
    /// <param name="isSuccess">Indicates whether the operation succeeded.</param>
    /// <param name="error">The structured error associated with a failure, or <see cref="ResultError.None"/> on success.</param>
    internal Result(T? value, bool isSuccess, ResultError error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    /// <summary>
    /// Gets the payload value produced by a successful operation.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when accessed on a failed result (<see cref="Result.IsFailure"/> is <see langword="true"/>).
    /// </exception>
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException($"Cannot access Value on a failed result ({Error.Code}: {Error.Message}).");

    /// <summary>
    /// Attempts to retrieve the payload value without throwing if the result represents a failure.
    /// </summary>
    /// <param name="value">When this method returns <see langword="true"/>, contains the payload value; otherwise, <see langword="default"/>.</param>
    /// <returns><see langword="true"/> if the result succeeded; otherwise, <see langword="false"/>.</returns>
    public bool TryGetValue(out T? value)
    {
        if (IsSuccess)
        {
            value = _value;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>
    /// Maps this result to a value by invoking either <paramref name="onSuccess"/> or <paramref name="onFailure"/>.
    /// </summary>
    /// <typeparam name="TResult">The projection result type.</typeparam>
    /// <param name="onSuccess">Callback invoked with <see cref="Value"/> when <see cref="Result.IsSuccess"/> is <see langword="true"/>.</param>
    /// <param name="onFailure">Callback invoked with <see cref="Result.Error"/> when <see cref="Result.IsFailure"/> is <see langword="true"/>.</param>
    /// <returns>The value returned by the matching callback.</returns>
    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<ResultError, TResult> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return IsSuccess ? onSuccess(_value!) : onFailure(Error);
    }
}
