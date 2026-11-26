using System.ComponentModel.DataAnnotations;
using Specialist.Api.Models;

namespace Specialist.Api.Contracts;

public sealed class CreateLeadRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [Phone]
    public string Phone { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [EnumDataType(typeof(ClientType))]
    public ClientType ClientType { get; init; }
}
