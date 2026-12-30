using System.ComponentModel.DataAnnotations;
using Werecodent.JitterbugMusicSuite.Models.Conversion;
using Werecodent.JitterbugMusicSuite.Models.Conversion.Simple;

namespace Werecodent.JitterbugMusicSuite.Models.OpenSubsonic.System;

/// <summary>A user's license status.</summary>
public sealed class LicenseDto()
    : SubsonicContent<LicenseDto>("license", _ConvertAttributeHints, null)
{
    /// <inheritdoc cref="XmlHintSerializable{T}.AttributeHints" path="/summary"/>
    private static readonly IEnumerable<IConvertHint<LicenseDto>> _ConvertAttributeHints =
    [
        new BoolConvertHint<LicenseDto>("valid", m => m.Valid, (m, v) => m.Valid = v),
        new StringConvertHint<LicenseDto>("email", m => m.Email, (m, v) => m.Email = v),
        new DateTimeOffsetConvertHint<LicenseDto>(
            "licenseExpires",
            m => m.LicenseExpires,
            (m, v) => m.LicenseExpires = v
        ),
        new DateTimeOffsetConvertHint<LicenseDto>(
            "trialExpires",
            m => m.TrialExpires,
            (m, v) => m.TrialExpires = v
        ),
    ];

    /// <summary>If the license is useable.</summary>
    [Required]
    public bool? Valid { get; set; }

    /// <summary>Related user's email.</summary>
    public string? Email { get; set; }

    /// <summary>Date for the license end. [ISO 8601]</summary>
    public DateTimeOffset? LicenseExpires { get; set; }

    /// <summary>Date for the trial end. [ISO 8601]</summary>
    public DateTimeOffset? TrialExpires { get; set; }
}
