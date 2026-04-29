namespace ZugferdValidator.Domain.Models;

/// <summary>
/// Represents a single validation issue found during invoice validation.
/// </summary>
public class ValidationIssue
{
    /// <summary>
    /// The rule identifier (e.g., "BR-CO-10", "XSD", "BR-DE-19").
    /// </summary>
    public string RuleId { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable description of the issue.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Severity of this issue.
    /// </summary>
    public ValidationSeverity Severity { get; set; } = ValidationSeverity.Error;

    /// <summary>
    /// The field or element path where the issue was found (e.g., "Invoice/TaxTotal/TaxAmount").
    /// </summary>
    public string? Field { get; set; }

    /// <summary>
    /// The line item index (0-based) if the issue is related to a specific line item, null otherwise.
    /// </summary>
    public int? LineItemIndex { get; set; }

    /// <summary>
    /// The expected value, if applicable.
    /// </summary>
    public string? ExpectedValue { get; set; }

    /// <summary>
    /// The actual value found, if applicable.
    /// </summary>
    public string? ActualValue { get; set; }

    public override string ToString() =>
        $"[{Severity}] {RuleId}: {Message}" +
        (Field != null ? $" (field: {Field})" : "") +
        (LineItemIndex.HasValue ? $" (line item: {LineItemIndex})" : "");
}
