using ZugferdValidator.Domain.Models;
using ZugferdValidator.Domain.Rules;

namespace ZugferdValidator.Infrastructure.Validation.Rules;

/// <summary>
/// BR-CL-04: Validates that the currency code is a valid ISO 4217 code.
/// </summary>
public class CurrencyCodeRule : IValidationRule
{
    public string RuleId => RuleIdentifiers.BR_CL_04;
    public string Description => "Currency code must be a valid ISO 4217 code";
    public ValidationSeverity Severity => ValidationSeverity.Error;

    /// <summary>
    /// Common ISO 4217 currency codes used in European e-invoicing.
    /// </summary>
    private static readonly HashSet<string> ValidCurrencyCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        "EUR", "USD", "GBP", "CHF", "SEK", "NOK", "DKK", "PLN", "CZK", "HUF",
        "RON", "BGN", "HRK", "ISK", "TRY", "RUB", "UAH", "JPY", "CNY", "AUD",
        "CAD", "NZD", "ZAR", "BRL", "MXN", "INR", "KRW", "SGD", "HKD", "TWD"
    };

    public IEnumerable<ValidationIssue> Validate(Invoice invoice)
    {
        if (string.IsNullOrWhiteSpace(invoice.CurrencyCode))
            yield break; // Handled by MandatoryFieldsRule

        if (!ValidCurrencyCodes.Contains(invoice.CurrencyCode))
        {
            yield return new ValidationIssue
            {
                RuleId = RuleId,
                Severity = ValidationSeverity.Error,
                Message = $"Currency code '{invoice.CurrencyCode}' is not a recognized ISO 4217 code",
                Field = "InvoiceCurrencyCode",
                ActualValue = invoice.CurrencyCode,
                ExpectedValue = "Valid ISO 4217 code (e.g., EUR, USD, CHF)"
            };
        }
    }
}
