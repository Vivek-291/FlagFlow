using System.ComponentModel.DataAnnotations;

namespace FlagFlow.API.DTOs.Features;

public sealed class UpdateFeatureFlagRequest
{
    [Required]
    [StringLength(150)]
    public string Name { get; init; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; init; }

    [Required]
    public bool? IsEnabled { get; init; }
}