using Specialist.Api.Contracts;

namespace Specialist.Api.Services;

public sealed class FailingPrimaryEmailService : IPrimaryEmailService
{
    public Task SendAsync(CreateLeadRequest lead, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        throw new InvalidOperationException(
            "The primary corporate mail server is temporarily unavailable.");
    }
}
