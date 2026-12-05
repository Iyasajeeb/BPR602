
using Ticketak.Domain.Common.Results;

namespace Ticketak.Domain.Tests.Common.Results;

public class ErrorTests
{
    [Theory]
    [InlineData(ErrorKind.Failure)]
    [InlineData(ErrorKind.Unexpected)]
    [InlineData(ErrorKind.Validation)]
    [InlineData(ErrorKind.Conflict)]
    [InlineData(ErrorKind.NotFound)]
    [InlineData(ErrorKind.Unauthorized)]
    [InlineData(ErrorKind.Forbidden)]
    public void ErrorFactories_ShouldCreateCorrectType(ErrorKind expectedType)
    {
        // Act
        var error = expectedType switch
        {
            ErrorKind.Failure =>
                Error.Failure("Test.Code", "Description"),

            ErrorKind.Unexpected =>
                Error.Unexpected("Test.Code", "Description"),

            ErrorKind.Validation =>
                Error.Validation("Test.Code", "Description"),

            ErrorKind.Conflict =>
                Error.Conflict("Test.Code", "Description"),

            ErrorKind.NotFound =>
                Error.NotFound("Test.Code", "Description"),

            ErrorKind.Unauthorized =>
                Error.Unauthorized("Test.Code", "Description"),

            ErrorKind.Forbidden =>
                Error.Forbidden("Test.Code", "Description"),

            _ => throw new ArgumentOutOfRangeException()
        };

        // Assert
        Assert.Equal("Test.Code", error.Code);
        Assert.Equal("Description", error.Description);
        Assert.Equal(expectedType, error.Type);
    }
}
