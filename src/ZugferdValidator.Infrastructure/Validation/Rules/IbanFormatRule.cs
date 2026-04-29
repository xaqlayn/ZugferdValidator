using System.Text.RegularExpressions;
using ZugferdValidator.Domain.Models;
using ZugferdValidator.Domain.Rules;

namespace ZugferdValidator.Infrastructure.Validation.Rules;

/// <summary>
/// BR-DE-19: Validates IBAN format according to ISO 13616.
/// Checks country code, length, and check digit structure.
/// </summary>
public partial class IbanFormatRule : IValidationRule
{
    public string RuleId => RuleIdentifiers.BR_DE_19;
    public string Description => "IBAN must be in valid ISO 13616 format";
    public ValidationSeverity Severity => ValidationSeverity.Error;

    /// <summary>
    /// IBAN lengths by country code (most common EU countries).
    /// </summary>
    private static readonly Dictionary<string, int> IbanLengths = new()
    {
        ["DE"] = 22, ["AT"] = 20, ["CH"] = 21, ["FR"] = 27, ["IT"] = 27,
        ["ES"] = 24, ["NL"] = 18, ["BE"] = 16, ["LU"] = 20, ["GB"] = 22,
        ["IE"] = 22, ["PT"] = 25, ["PL"] = 28, ["CZ"] = 24, ["DK"] = 18,
        ["SE"] = 24, ["NO"] = 15, ["FI"] = 18, ["HU"] = 28, ["RO"] = 24,
        ["BG"] = 22, ["HR"] = 21, ["SK"] = 24, ["SI"] = 19, ["LT"] = 20,
        ["LV"] = 21, ["EE"] = 20, ["CY"] = 28, ["MT"] = 31, ["GR"] = 27,
    };

    public IEnumerable<ValidationIssue> Validate(Invoice invoice)
    {
        if (string.IsNullOrWhiteSpace(invoice.PaymentIban))
            yield break; // IBAN is optional — only validate if present

        var iban = invoice.PaymentIban.Replace(" ", "").ToUpperInvariant();

        // Must start with 2 letters (country code) followed by 2 digits (check digits)
        if (!IbanPattern().IsMatch(iban))
        {
            yield return new ValidationIssue
            {
                RuleId = RuleId,
                Severity = ValidationSeverity.Error,
                Message = $"IBAN '{invoice.PaymentIban}' does not match the expected format " +
                          "(2 letter country code + 2 check digits + BBAN)",
                Field = "PaymentIban",
                ActualValue = invoice.PaymentIban
            };
            yield break;
        }

        // Check country-specific length
        var countryCode = iban[..2];
        if (IbanLengths.TryGetValue(countryCode, out var expectedLength))
        {
            if (iban.Length != expectedLength)
            {
                yield return new ValidationIssue
                {
                    RuleId = RuleId,
                    Severity = ValidationSeverity.Error,
                    Message = $"IBAN for country {countryCode} should be {expectedLength} characters, " +
                              $"but is {iban.Length} characters",
                    Field = "PaymentIban",
                    ExpectedValue = expectedLength.ToString(),
                    ActualValue = iban.Length.ToString()
                };
                yield break;
            }
        }

        // Validate check digits using MOD 97-10 (ISO 7064)
        if (!ValidateCheckDigits(iban))
        {
            yield return new ValidationIssue
            {
                RuleId = RuleId,
                Severity = ValidationSeverity.Error,
                Message = $"IBAN '{invoice.PaymentIban}' has invalid check digits",
                Field = "PaymentIban",
                ActualValue = invoice.PaymentIban
            };
        }
    }

    private static bool ValidateCheckDigits(string iban)
    {
        // Move first 4 characters to end
        var rearranged = iban[4..] + iban[..4];

        // Convert letters to numbers (A=10, B=11, ..., Z=35)
        var numericString = string.Concat(rearranged.Select(c =>
            char.IsLetter(c) ? (c - 'A' + 10).ToString() : c.ToString()));

        // Calculate MOD 97
        var remainder = 0;
        foreach (var digit in numericString)
        {
            remainder = (remainder * 10 + (digit - '0')) % 97;
        }

        return remainder == 1;
    }

    [GeneratedRegex(@"^[A-Z]{2}\d{2}[A-Z0-9]+$")]
    private static partial Regex IbanPattern();
}
