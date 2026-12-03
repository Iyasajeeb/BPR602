namespace Ticketak.Domain.CinemaManagement.Halls.HallLayouts;

public readonly record struct HallLayoutVersion
{
    public int Value { get; }

    private HallLayoutVersion(int value)
    {
        Value = value;
    }

    public static HallLayoutVersion First =>
        new(1);

    internal static HallLayoutVersion From(int value)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(nameof(value));

        return new HallLayoutVersion(value);
    }

    public HallLayoutVersion Next()
    {
        if (Value <= 0)
            throw new InvalidOperationException(
                "An uninitialized layout version cannot be incremented.");

        return new HallLayoutVersion(
            checked(Value + 1));
    }

    public override string ToString() =>
        Value.ToString();
}