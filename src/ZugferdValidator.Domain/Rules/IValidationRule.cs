using ZugferdValidator.Domain.Models;

namespace ZugferdValidator.Domain.Rules;

/// <summary>
/// Interface for a single business validation rule.
/// Each rule checks one specific aspect of the invoice.
/// </summary>
public interface IValidationRule
{
    /// <summary>
    /// The rule identifier (e.g., "BR-CO-10", "BR-DE-19").
    /// </summary>
    string RuleId { get; }

    /// <summary>
    /// Human-readable description of what this rule checks.
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Default severity if this rule fails.
    /// </summary>
    ValidationSeverity Severity { get; }

    /// <summary>
    /// Validates the invoice against this rule.
    /// </summary>
    /// <param name="invoice">The parsed invoice.</param>
    /// <returns>Any issues found. Empty if the invoice passes this rule.</returns>
    IEnumerable<ValidationIssue> Validate(Invoice invoice);
}
