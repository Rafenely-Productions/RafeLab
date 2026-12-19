using RafeLab.Core.Common;

namespace RafeLab.Tests.Core;

public sealed class ResultTests
{
    [Fact]
    public void Success_WithoutPayload_SetsExpectedStateAndMatchesOnSuccess()
    {
        Result result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.True(result.Error.IsNone);
        Assert.Equal("ok", result.Match(() => "ok", err => err.Code));
    }

    [Fact]
    public void Failure_WithError_SetsExpectedStateAndMatchesOnFailure()
    {
        Result result = Result.Failure("Common.InvalidArgument", "Invalid input.");

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.False(result.Error.IsNone);
        Assert.Equal("Common.InvalidArgument", result.Error.Code);
        Assert.Equal("Invalid input.", result.Error.Message);
        Assert.Equal("Common.InvalidArgument", result.Match(() => "ok", err => err.Code));
    }

    [Fact]
    public void GenericSuccess_ExposesValueAndTryGetValueReturnsTrue()
    {
        Result<int> result = Result.Success(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
        Assert.True(result.TryGetValue(out int value));
        Assert.Equal(42, value);
        Assert.Equal(84, result.Match(v => v * 2, _ => -1));
    }

    [Fact]
    public void GenericFailure_TryGetValueReturnsFalseAndValueThrows()
    {
        ResultError expected = new("Domain.NotFound", "Resource missing.");
        Result<string> result = Result.Failure<string>(expected);

        Assert.True(result.IsFailure);
        Assert.Equal(expected, result.Error);
        Assert.False(result.TryGetValue(out string? value));
        Assert.Null(value);
        Assert.Equal("Domain.NotFound", result.Match(v => v, err => err.Code));
        Assert.Throws<InvalidOperationException>(() => _ = result.Value);
    }

    [Fact]
    public void Failure_WithEmptyErrorCode_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Result.Failure(ResultError.None));
        Assert.Throws<ArgumentException>(() => Result.Failure("   ", "Missing code."));
    }
}
