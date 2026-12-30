using System.ComponentModel.DataAnnotations;

namespace FlagFlow.API.DTOs.Features;

public sealed class CreateFeatureFlagRequest
{
    [Required]
    [StringLength(100)]
    [RegularExpression(@"^[a-zA-Z][a-zA-Z0-9_-]*$")]
    public string Key { get; init; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Name { get; init; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; init; }
}