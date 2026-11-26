using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Specialist.Api.Contracts;
using Specialist.Api.Controllers;
using Specialist.Api.Models;
using Specialist.Api.Services;

namespace Specialist.Api.Tests;

public sealed class LeadsControllerTests
{
    [Fact]
    public async Task Create_WhenPrimaryFails_RoutesLegalEntityToCorporateBackupAndReturnsOk()
    {
        var backup = new RecordingBackupEmailService();
        var controller = new LeadsController(
            new ThrowingPrimaryEmailService(),
            backup,
            NullLogger<LeadsController>.Instance);
        var request = new CreateLeadRequest
        {
            Name = "ООО Пример",
            Phone = "+7 999 123-45-67",
            Email = "contact@example.ru",
            ClientType = ClientType.LegalEntity
        };

        var result = await controller.Create(request, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<CreateLeadResponse>(okResult.Value);
        Assert.Equal("Заявка принята.", response.Message);
        Assert.Equal("specialist.corp@yandex.ru", backup.Recipient);
        Assert.Same(request, backup.Lead);
    }

    private sealed class ThrowingPrimaryEmailService : IPrimaryEmailService
    {
        public Task SendAsync(CreateLeadRequest lead, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("Mail server is unavailable.");
    }

    private sealed class RecordingBackupEmailService : IBackupEmailService
    {
        public CreateLeadRequest? Lead { get; private set; }
        public string? Recipient { get; private set; }

        public Task SendAsync(
            CreateLeadRequest lead,
            string recipient,
            CancellationToken cancellationToken)
        {
            Lead = lead;
            Recipient = recipient;
            return Task.CompletedTask;
        }
    }
}
