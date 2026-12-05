
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Tests.Common.Results;

public class ResultTests
{
    [Fact]
    public void Success_ShouldReturnSuccessfulResult()
    {
        // Act
        var result = Result.Success();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Failure_ShouldContainProvidedError()
    {
        // Arrange
        var error = Error.Validation("Test.Invalid", "Invalid input.");

        // Act
        var result = Result.Failure(error);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Single(result.Errors);
        Assert.Equal(error, result.Errors[0]);
    }

    [Fact]
    public void Failure_WithMultipleErrors_ShouldContainAllErrors()
    {
        // Arrange
        var errors = new[]
        {
            Error.Validation("Test.First", "First error."),
            Error.Validation("Test.Second", "Second error.")
        };

        // Act
        var result = Result.Failure(errors);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void Failure_WithEmptyErrors_ShouldThrow()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => Result.Failure(Array.Empty<Error>()));
    }

    [Fact]
    public void Failure_WithNullError_ShouldThrow()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => Result.Failure((Error)null!));
    }

    [Fact]
    public void GenericSuccess_ShouldExposeValue()
    {
        var result = Result<string>.Success("Ticketak");

        Assert.True(result.IsSuccess);
        Assert.Equal("Ticketak", result.Value);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void GenericFailure_ShouldNotExposeValue()
    {
        var error = Error.NotFound("Test.NotFound", "Not found.");

        var result = Result<string>.Failure(error);

        Assert.True(result.IsFailure);

        Assert.Throws<InvalidOperationException>(
            () => _ = result.Value);
    }

    [Fact]
    public void GenericFailure_WithMultipleErrors_ShouldPreserveErrors()
    {
        var errors = new[]
        {
            Error.Validation("Test.One", "First."),
            Error.Validation("Test.Two", "Second.")
        };

        var result = Result<string>.Failure(errors);

        Assert.True(result.IsFailure);
        Assert.Equal(2, result.Errors.Count);
    }

}
