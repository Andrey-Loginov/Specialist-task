using Microsoft.AspNetCore.Mvc;
using Specialist.Api.Contracts;
using Specialist.Api.Models;
using Specialist.Api.Services;

namespace Specialist.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class LeadsController : ControllerBase
{
    private const string CorporateBackupEmail = "specialist.corp@yandex.ru";
    private const string IndividualBackupEmail = "specialist.ufl@yandex.ru";

    private readonly IPrimaryEmailService _primaryEmailService;
    private readonly IBackupEmailService _backupEmailService;
    private readonly ILogger<LeadsController> _logger;

    public LeadsController(
        IPrimaryEmailService primaryEmailService,
        IBackupEmailService backupEmailService,
        ILogger<LeadsController> logger)
    {
        _primaryEmailService = primaryEmailService;
        _backupEmailService = backupEmailService;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType<CreateLeadResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateLeadResponse>> Create(
        [FromBody] CreateLeadRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await _primaryEmailService.SendAsync(request, cancellationToken);
        }
        catch (Exception exception) when (
            exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            var recipient = request.ClientType == ClientType.LegalEntity
                ? CorporateBackupEmail
                : IndividualBackupEmail;

            _logger.LogWarning(
                exception,
                "Primary email delivery failed. Redirecting lead to {Recipient}.",
                recipient);

            await _backupEmailService.SendAsync(request, recipient, cancellationToken);
        }

        return Ok(new CreateLeadResponse("Заявка принята."));
    }
}
