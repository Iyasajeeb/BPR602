namespace Ticketak.Domain.Common.Results;

public sealed class Result<TValue>
{
    private readonly TValue? _value;
    private readonly IReadOnlyList<Error> _errors;

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public TValue Value =>
        IsSuccess
            ? _value!
            : throw new InvalidOperationException(
                "Cannot access the value of a failed result.");

    public IReadOnlyList<Error> Errors => _errors;

    private Result(
        TValue? value,
        bool isSuccess,
        IReadOnlyList<Error> errors)
    {
        _value = value;
        IsSuccess = isSuccess;
        _errors = errors;
    }

    public static Result<TValue> Success(TValue value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new Result<TValue>(
            value,
            isSuccess: true,
            errors: Array.Empty<Error>());
    }

    public static Result<TValue> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result<TValue>(
            default,
            isSuccess: false,
            errors: Array.AsReadOnly(new[] { error }));
    }

    public static Result<TValue> Failure(IEnumerable<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        var errorList = errors.ToArray();

        if (errorList.Length == 0)
            throw new ArgumentException(
                "At least one error must be provided.",
                nameof(errors));

        return new Result<TValue>(
            default,
            isSuccess: false,
            errors: Array.AsReadOnly(errorList));
    }
}