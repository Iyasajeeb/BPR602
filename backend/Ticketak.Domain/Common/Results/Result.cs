namespace Ticketak.Domain.Common.Results;

public sealed class Result
{
    private readonly IReadOnlyList<Error> _errors;

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public IReadOnlyList<Error> Errors => _errors;

    private Result(bool isSuccess, IReadOnlyList<Error> errors)
    {
        IsSuccess = isSuccess;
        _errors = errors;
    }

    public static Result Success()
    {
        return new Result(
            isSuccess: true,
            errors: Array.Empty<Error>());
    }

    public static Result Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result(
            isSuccess: false,
            errors: Array.AsReadOnly(new[] { error }));
    }

    public static Result Failure(IEnumerable<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        var errorList = errors.ToArray();

        if (errorList.Length == 0)
            throw new ArgumentException(
                "At least one error must be provided.",
                nameof(errors));

        return new Result(
            isSuccess: false,
            errors: Array.AsReadOnly(errorList));
    }
}