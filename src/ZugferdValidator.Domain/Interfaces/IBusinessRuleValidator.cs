using ZugferdValidator.Domain.Models;

namespace ZugferdValidator.Domain.Interfaces;

/// <summary>
/// Runs business logic validation rules against a parsed invoice.
/// </summary>
public interface IBusinessRuleValidator
{
    /// <summary>
    /// Validates the parsed invoice against all registered business rules.
    /// </summary>
    /// <param name="invoice">The parsed invoice to validate.</param>
    /// <returns>A list of validation issues found.</returns>
    IReadOnlyList<ValidationIssue> Validate(Invoice invoice);
}
