using Specialist.Api.Models;

namespace Specialist.Api.Services;

public sealed class DiscountCalculator(TimeProvider timeProvider) : IDiscountCalculator
{
    private const decimal HotGroupDiscount = 0.20m;
    private const decimal GraduateDiscount = 0.30m;
    private static readonly TimeSpan HotGroupThreshold = TimeSpan.FromDays(5);

    public decimal CalculateTotal(IReadOnlyCollection<Course> courses, bool isGraduate)
    {
        ArgumentNullException.ThrowIfNull(courses);

        var now = timeProvider.GetUtcNow();

        return courses.Sum(course =>
        {
            ArgumentNullException.ThrowIfNull(course);

            if (course.Price < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(courses),
                    "Course price cannot be negative.");
            }

            var timeToStart = course.StartsAt - now;
            var isHotGroup = timeToStart >= TimeSpan.Zero && timeToStart < HotGroupThreshold;
            var discount = Math.Max(
                isHotGroup ? HotGroupDiscount : 0m,
                isGraduate ? GraduateDiscount : 0m);

            return decimal.Round(
                course.Price * (1m - discount),
                2,
                MidpointRounding.AwayFromZero);
        });
    }
}
