using ZugferdValidator.Domain.Models;
using ZugferdValidator.Domain.Rules;

namespace ZugferdValidator.Infrastructure.Validation.Rules;

/// <summary>
/// BR-CO-10 / BR-CO-13: Validates that monetary totals are consistent.
/// - Sum of line net amounts should equal LineTotalAmount
/// - LineTotalAmount + TaxTotalAmount should equal GrandTotalAmount
/// </summary>
public class TotalAmountRule : IValidationRule
{
    public string RuleId => RuleIdentifiers.BR_CO_13;
    public string Description => "Invoice total amounts must be consistent";
    public ValidationSeverity Severity => ValidationSeverity.Error;

    /// <summary>Rounding tolerance for decimal comparisons (0.01).</summary>
    private const decimal Tolerance = 0.01m;

    public IEnumerable<ValidationIssue> Validate(Invoice invoice)
    {
        // BR-CO-10: Sum of line net amounts = LineTotalAmount
        if (invoice.LineItems.Count > 0)
        {
            var calculatedLineTotal = invoice.LineItems.Sum(li => li.NetAmount);
            if (Math.Abs(calculatedLineTotal - invoice.LineTotalAmount) > Tolerance)
            {
                yield return new ValidationIssue
                {
                    RuleId = RuleIdentifiers.BR_CO_10,
                    Severity = ValidationSeverity.Error,
                    Message = $"Sum of line item net amounts ({calculatedLineTotal:F2}) does not equal " +
                              $"the invoice line total amount ({invoice.LineTotalAmount:F2})",
                    Field = "LineTotalAmount",
                    ExpectedValue = calculatedLineTotal.ToString("F2"),
                    ActualValue = invoice.LineTotalAmount.ToString("F2")
                };
            }
        }

        // BR-CO-13: LineTotalAmount + TaxTotalAmount = GrandTotalAmount
        var expectedGrandTotal = invoice.LineTotalAmount + invoice.TaxTotalAmount;
        if (Math.Abs(expectedGrandTotal - invoice.GrandTotalAmount) > Tolerance)
        {
            yield return new ValidationIssue
            {
                RuleId = RuleIdentifiers.BR_CO_13,
                Severity = ValidationSeverity.Error,
                Message = $"LineTotalAmount ({invoice.LineTotalAmount:F2}) + TaxTotalAmount ({invoice.TaxTotalAmount:F2}) " +
                          $"= {expectedGrandTotal:F2}, but GrandTotalAmount is {invoice.GrandTotalAmount:F2}",
                Field = "GrandTotalAmount",
                ExpectedValue = expectedGrandTotal.ToString("F2"),
                ActualValue = invoice.GrandTotalAmount.ToString("F2")
            };
        }

        // Check DuePayableAmount = GrandTotalAmount - PrepaidAmount
        var expectedDue = invoice.GrandTotalAmount - invoice.PrepaidAmount;
        if (invoice.DuePayableAmount > 0 && Math.Abs(expectedDue - invoice.DuePayableAmount) > Tolerance)
        {
            yield return new ValidationIssue
            {
                RuleId = RuleIdentifiers.BR_CO_13,
                Severity = ValidationSeverity.Warning,
                Message = $"GrandTotalAmount ({invoice.GrandTotalAmount:F2}) - PrepaidAmount ({invoice.PrepaidAmount:F2}) " +
                          $"= {expectedDue:F2}, but DuePayableAmount is {invoice.DuePayableAmount:F2}",
                Field = "DuePayableAmount",
                ExpectedValue = expectedDue.ToString("F2"),
                ActualValue = invoice.DuePayableAmount.ToString("F2")
            };
        }
    }
}
