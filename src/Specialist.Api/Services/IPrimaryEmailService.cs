using Specialist.Api.Contracts;

namespace Specialist.Api.Services;

public interface IPrimaryEmailService
{
    Task SendAsync(CreateLeadRequest lead, CancellationToken cancellationToken);
}
