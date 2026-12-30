using System.ComponentModel.DataAnnotations;
using FlagFlow.API.Enums;

namespace FlagFlow.API.DTOs.Targets;

public sealed class CreateFeatureTargetRequest
    : IValidatableObject
{
    [Required]
    [EnumDataType(typeof(TargetType))]
    public TargetType? TargetType { get; init; }

    [Required]
    [StringLength(100)]
    public string TenantId { get; init; } = string.Empty;

    [StringLength(100)]
    public string? UserId { get; init; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (TargetType == Enums.TargetType.Tenant &&
            UserId is not null)
        {
            yield return new ValidationResult(
                "UserId must be null for tenant targeting.",
                new[] { nameof(UserId) });
        }

        if (TargetType == Enums.TargetType.User &&
            string.IsNullOrWhiteSpace(UserId))
        {
            yield return new ValidationResult(
                "UserId is required for user targeting.",
                new[] { nameof(UserId) });
        }
    }
}