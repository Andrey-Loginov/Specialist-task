using Specialist.Api.Contracts;

namespace Specialist.Api.Services;

public interface IBackupEmailService
{
    Task SendAsync(
        CreateLeadRequest lead,
        string recipient,
        CancellationToken cancellationToken);
}
