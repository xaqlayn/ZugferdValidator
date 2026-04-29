namespace ZugferdValidator.Domain.Models;

/// <summary>
/// Aggregated validation result for a single invoice.
/// Contains the parsed invoice data, all issues found, and overall pass/fail status.
/// </summary>
public class ValidationResult
{
    /// <summary>The source file name of the validated invoice.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>The file size in bytes.</summary>
    public long FileSizeBytes { get; set; }

    /// <summary>Whether the extracted XML passed XSD schema validation.</summary>
    public bool XsdValid { get; set; }

    /// <summary>Whether the invoice passed all business rule checks.</summary>
    public bool BusinessRulesValid => !Issues.Any(i =>
        i.Severity == ValidationSeverity.Error && i.RuleId != "XSD");

    /// <summary>Overall validity — true only if both XSD and business rules pass.</summary>
    public bool IsValid => XsdValid && BusinessRulesValid;

    /// <summary>All validation issues found (errors, warnings, info).</summary>
    public List<ValidationIssue> Issues { get; set; } = new();

    /// <summary>The parsed invoice data (null if XML extraction or parsing failed).</summary>
    public Invoice? ParsedInvoice { get; set; }

    /// <summary>The raw extracted XML (for display/debugging).</summary>
    public string? ExtractedXml { get; set; }

    /// <summary>Time taken to validate this invoice.</summary>
    public TimeSpan Duration { get; set; }

    /// <summary>Timestamp when validation was performed.</summary>
    public DateTime ValidatedAt { get; set; } = DateTime.UtcNow;

    // --- Computed Properties ---

    /// <summary>Number of errors.</summary>
    public int ErrorCount => Issues.Count(i => i.Severity == ValidationSeverity.Error);

    /// <summary>Number of warnings.</summary>
    public int WarningCount => Issues.Count(i => i.Severity == ValidationSeverity.Warning);

    /// <summary>Number of informational notes.</summary>
    public int InfoCount => Issues.Count(i => i.Severity == ValidationSeverity.Info);
}
