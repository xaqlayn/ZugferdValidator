using System.Text.RegularExpressions;
using ZugferdValidator.Domain.Models;
using ZugferdValidator.Domain.Rules;

namespace ZugferdValidator.Infrastructure.Validation.Rules;

/// <summary>
/// BR-DE-VAT: Validates VAT identification number format.
/// Checks that the VAT ID starts with a valid 2-letter EU country code
/// followed by the country-specific format.
/// </summary>
public partial class VatNumberRule : IValidationRule
{
    public string RuleId => RuleIdentifiers.BR_DE_VAT;
    public string Description => "VAT identification number must be in valid format";
    public ValidationSeverity Severity => ValidationSeverity.Error;

    /// <summary>
    /// VAT number patterns by country code (simplified regex).
    /// </summary>
    private static readonly Dictionary<string, string> VatPatterns = new()
    {
        ["DE"] = @"^DE\d{9}$",           // Germany: DE + 9 digits
        ["AT"] = @"^ATU\d{8}$",           // Austria: ATU + 8 digits
        ["FR"] = @"^FR[A-Z0-9]{2}\d{9}$", // France: FR + 2 chars + 9 digits
        ["IT"] = @"^IT\d{11}$",           // Italy: IT + 11 digits
        ["ES"] = @"^ES[A-Z0-9]\d{7}[A-Z0-9]$", // Spain
        ["NL"] = @"^NL\d{9}B\d{2}$",     // Netherlands
        ["BE"] = @"^BE[01]\d{9}$",        // Belgium
        ["CH"] = @"^CHE\d{9}$",           // Switzerland (not EU but common)
        ["GB"] = @"^GB\d{9}$",            // UK
        ["PL"] = @"^PL\d{10}$",           // Poland
        ["CZ"] = @"^CZ\d{8,10}$",        // Czech Republic
    };

    public IEnumerable<ValidationIssue> Validate(Invoice invoice)
    {
        // Validate seller VAT ID
        if (!string.IsNullOrWhiteSpace(invoice.SellerVatId))
        {
            var issues = ValidateVatId(invoice.SellerVatId, "Seller VAT ID (BT-31)", "SellerVatId");
            foreach (var issue in issues) yield return issue;
        }

        // Validate buyer VAT ID (if present)
        if (!string.IsNullOrWhiteSpace(invoice.BuyerVatId))
        {
            var issues = ValidateVatId(invoice.BuyerVatId, "Buyer VAT ID (BT-48)", "BuyerVatId");
            foreach (var issue in issues) yield return issue;
        }
    }

    private IEnumerable<ValidationIssue> ValidateVatId(string vatId, string fieldDescription, string fieldName)
    {
        var cleaned = vatId.Replace(" ", "").ToUpperInvariant();

        // Must be at least 4 characters (2 country + minimum 2 digits)
        if (cleaned.Length < 4)
        {
            yield return new ValidationIssue
            {
                RuleId = RuleId,
                Severity = ValidationSeverity.Error,
                Message = $"{fieldDescription} '{vatId}' is too short",
                Field = fieldName,
                ActualValue = vatId
            };
            yield break;
        }

        // Must start with 2 letters
        if (!char.IsLetter(cleaned[0]) || !char.IsLetter(cleaned[1]))
        {
            yield return new ValidationIssue
            {
                RuleId = RuleId,
                Severity = ValidationSeverity.Error,
                Message = $"{fieldDescription} '{vatId}' must start with a 2-letter country code",
                Field = fieldName,
                ActualValue = vatId
            };
            yield break;
        }

        var countryCode = cleaned[..2];

        // Check country-specific pattern if known
        if (VatPatterns.TryGetValue(countryCode, out var pattern))
        {
            if (!Regex.IsMatch(cleaned, pattern))
            {
                yield return new ValidationIssue
                {
                    RuleId = RuleId,
                    Severity = ValidationSeverity.Error,
                    Message = $"{fieldDescription} '{vatId}' does not match the expected format for country {countryCode}",
                    Field = fieldName,
                    ActualValue = vatId,
                    ExpectedValue = $"Pattern: {pattern}"
                };
            }
        }
        else
        {
            // Unknown country — just check basic alphanumeric format
            if (!AlphanumericPattern().IsMatch(cleaned))
            {
                yield return new ValidationIssue
                {
                    RuleId = RuleId,
                    Severity = ValidationSeverity.Warning,
                    Message = $"{fieldDescription} '{vatId}' contains invalid characters",
                    Field = fieldName,
                    ActualValue = vatId
                };
            }
        }
    }

    [GeneratedRegex(@"^[A-Z]{2}[A-Z0-9]+$")]
    private static partial Regex AlphanumericPattern();
}
