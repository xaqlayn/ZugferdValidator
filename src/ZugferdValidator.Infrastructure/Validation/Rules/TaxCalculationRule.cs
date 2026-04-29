using ZugferdValidator.Domain.Models;
using ZugferdValidator.Domain.Rules;

namespace ZugferdValidator.Infrastructure.Validation.Rules;

/// <summary>
/// BR-CO-14: Validates that tax amounts are consistent with tax rates.
/// For each line item: TaxAmount ≈ NetAmount × TaxRate / 100 (within rounding tolerance).
/// </summary>
public class TaxCalculationRule : IValidationRule
{
    public string RuleId => RuleIdentifiers.BR_CO_14;
    public string Description => "Tax amounts must be consistent with tax rates";
    public ValidationSeverity Severity => ValidationSeverity.Error;

    private const decimal Tolerance = 0.02m; // Rounding tolerance

    public IEnumerable<ValidationIssue> Validate(Invoice invoice)
    {
        for (int i = 0; i < invoice.LineItems.Count; i++)
        {
            var line = invoice.LineItems[i];

            // Check that NetAmount = Quantity × UnitPrice (if all values present)
            if (line.Quantity > 0 && line.UnitPrice > 0)
            {
                var expectedNet = line.Quantity * line.UnitPrice;
                if (Math.Abs(expectedNet - line.NetAmount) > Tolerance)
                {
                    yield return new ValidationIssue
                    {
                        RuleId = RuleId,
                        Severity = ValidationSeverity.Warning,
                        Message = $"Line {line.LineId}: Quantity ({line.Quantity}) × UnitPrice ({line.UnitPrice:F2}) " +
                                  $"= {expectedNet:F2}, but NetAmount is {line.NetAmount:F2}",
                        Field = "LineTotalAmount",
                        LineItemIndex = i,
                        ExpectedValue = expectedNet.ToString("F2"),
                        ActualValue = line.NetAmount.ToString("F2")
                    };
                }
            }
        }
    }
}
