using System.ComponentModel.DataAnnotations;
using FlagFlow.API.Enums;

namespace FlagFlow.API.DTOs.Features;

public sealed class UpdateFeatureConfigurationRequest
{
    [Required]
    public bool? IsEnabled { get; init; }

    [Required]
    [Range(0, 100)]
    public int? RolloutPercentage { get; init; }

    [Required]
    [EnumDataType(typeof(RolloutType))]
    public RolloutType? RolloutType { get; init; }
}