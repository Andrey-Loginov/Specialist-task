using Specialist.Api.Models;
using Specialist.Api.Services;

namespace Specialist.Api.Tests;

public sealed class DiscountCalculatorTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 25, 10, 0, 0, TimeSpan.Zero);
    private readonly DiscountCalculator _calculator = new(new FixedTimeProvider(Now));

    [Fact]
    public void CalculateTotal_AppliesHotDiscountOnlyWhenStartIsLessThanFiveDaysAway()
    {
        var courses = new[]
        {
            new Course("Hot course", 1_000m, Now.AddDays(4)),
            new Course("Boundary course", 1_000m, Now.AddDays(5))
        };

        var total = _calculator.CalculateTotal(courses, isGraduate: false);

        Assert.Equal(1_800m, total);
    }

    [Fact]
    public void CalculateTotal_UsesGraduateDiscountInsteadOfAddingDiscounts()
    {
        var courses = new[]
        {
            new Course("Hot course", 1_000m, Now.AddDays(2)),
            new Course("Regular course", 1_000m, Now.AddDays(10))
        };

        var total = _calculator.CalculateTotal(courses, isGraduate: true);

        Assert.Equal(1_400m, total);
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
