using Specialist.Api.Models;

namespace Specialist.Api.Services;

public interface IDiscountCalculator
{
    decimal CalculateTotal(IReadOnlyCollection<Course> courses, bool isGraduate);
}
