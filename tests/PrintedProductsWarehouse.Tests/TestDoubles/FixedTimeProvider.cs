namespace PrintedProductsWarehouse.Tests.TestDoubles;

/// <summary>
/// Clock that always shows the same time, in UTC, and never moves.
/// </summary>
internal sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => now;

    public override long GetTimestamp() => 0;
}
