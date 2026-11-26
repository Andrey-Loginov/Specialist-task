using System.Collections.Concurrent;
using Specialist.Api.Contracts;

namespace Specialist.Api.Services;

public sealed record SentLead(CreateLeadRequest Lead, string Recipient);

public sealed class InMemoryBackupEmailService : IBackupEmailService
{
    private readonly ConcurrentQueue<SentLead> _sentLeads = new();

    public IReadOnlyCollection<SentLead> SentLeads => _sentLeads.ToArray();

    public Task SendAsync(
        CreateLeadRequest lead,
        string recipient,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _sentLeads.Enqueue(new SentLead(lead, recipient));

        return Task.CompletedTask;
    }
}
