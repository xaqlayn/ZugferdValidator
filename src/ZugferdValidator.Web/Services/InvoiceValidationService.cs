using System.Diagnostics;
using Microsoft.Extensions.Logging;
using ZugferdValidator.Domain.Interfaces;
using ZugferdValidator.Domain.Models;

namespace ZugferdValidator.Web.Services;

/// <summary>
/// Orchestrates the full invoice validation pipeline:
/// Extract XML → Parse → XSD Validate → Business Rule Validate.
/// </summary>
public class InvoiceValidationService
{
    private readonly IXmlExtractor _xmlExtractor;
    private readonly IInvoiceParser _invoiceParser;
    private readonly ISchemaValidator _schemaValidator;
    private readonly IBusinessRuleValidator _businessRuleValidator;
    private readonly ILogger<InvoiceValidationService> _logger;

    /// <summary>
    /// In-memory store of all validation results for the current session.
    /// </summary>
    public List<ValidationResult> Results { get; } = new();

    public InvoiceValidationService(
        IXmlExtractor xmlExtractor,
        IInvoiceParser invoiceParser,
        ISchemaValidator schemaValidator,
        IBusinessRuleValidator businessRuleValidator,
        ILogger<InvoiceValidationService> logger)
    {
        _xmlExtractor = xmlExtractor;
        _invoiceParser = invoiceParser;
        _schemaValidator = schemaValidator;
        _businessRuleValidator = businessRuleValidator;
        _logger = logger;
    }

    /// <summary>
    /// Validates a PDF invoice file through the full pipeline.
    /// </summary>
    public async Task<ValidationResult> ValidateAsync(Stream pdfStream, string fileName, long fileSize)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new ValidationResult
        {
            FileName = fileName,
            FileSizeBytes = fileSize,
            ValidatedAt = DateTime.UtcNow
        };

        try
        {
            // Step 1: Extract XML from PDF
            _logger.LogInformation("Step 1: Extracting XML from {FileName}", fileName);
            var xml = _xmlExtractor.ExtractXml(pdfStream);

            if (string.IsNullOrWhiteSpace(xml))
            {
                result.Issues.Add(new ValidationIssue
                {
                    RuleId = "EXTRACT",
                    Severity = ValidationSeverity.Error,
                    Message = "No ZUGFeRD/Factur-X XML found embedded in the PDF. " +
                              "Ensure the PDF contains a factur-x.xml or ZUGFeRD-invoice.xml attachment."
                });
                result.XsdValid = false;
                stopwatch.Stop();
                result.Duration = stopwatch.Elapsed;
                Results.Add(result);
                return result;
            }

            result.ExtractedXml = xml;

            // Step 2: XSD Schema validation
            _logger.LogInformation("Step 2: XSD schema validation for {FileName}", fileName);
            var xsdIssues = _schemaValidator.Validate(xml);
            result.Issues.AddRange(xsdIssues);
            result.XsdValid = !xsdIssues.Any(i => i.Severity == ValidationSeverity.Error);

            // Step 3: Parse XML into Invoice model
            _logger.LogInformation("Step 3: Parsing CII XML for {FileName}", fileName);
            var invoice = _invoiceParser.Parse(xml);
            result.ParsedInvoice = invoice;

            // Step 4: Business rule validation
            _logger.LogInformation("Step 4: Business rule validation for {FileName}", fileName);
            var businessIssues = _businessRuleValidator.Validate(invoice);
            result.Issues.AddRange(businessIssues);

            // Propagate line-item-level issues to the line items themselves
            foreach (var issue in result.Issues.Where(i => i.LineItemIndex.HasValue))
            {
                var idx = issue.LineItemIndex!.Value;
                if (idx >= 0 && idx < invoice.LineItems.Count)
                {
                    invoice.LineItems[idx].Issues.Add(issue);
                    if (issue.Severity == ValidationSeverity.Error)
                        invoice.LineItems[idx].IsValid = false;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Validation failed for {FileName}", fileName);
            result.Issues.Add(new ValidationIssue
            {
                RuleId = "SYSTEM",
                Severity = ValidationSeverity.Error,
                Message = $"Validation failed: {ex.Message}"
            });
        }

        stopwatch.Stop();
        result.Duration = stopwatch.Elapsed;
        Results.Add(result);

        _logger.LogInformation("Validation of {FileName} complete: {Status} ({Errors} errors, {Warnings} warnings) in {Duration}ms",
            fileName, result.IsValid ? "VALID" : "INVALID", result.ErrorCount, result.WarningCount, stopwatch.ElapsedMilliseconds);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Validates a raw XML string (for testing or direct XML input).
    /// </summary>
    public ValidationResult ValidateXml(string xml, string sourceName = "direct-input.xml")
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new ValidationResult
        {
            FileName = sourceName,
            ExtractedXml = xml,
            ValidatedAt = DateTime.UtcNow
        };

        try
        {
            var xsdIssues = _schemaValidator.Validate(xml);
            result.Issues.AddRange(xsdIssues);
            result.XsdValid = !xsdIssues.Any(i => i.Severity == ValidationSeverity.Error);

            var invoice = _invoiceParser.Parse(xml);
            result.ParsedInvoice = invoice;

            var businessIssues = _businessRuleValidator.Validate(invoice);
            result.Issues.AddRange(businessIssues);
        }
        catch (Exception ex)
        {
            result.Issues.Add(new ValidationIssue
            {
                RuleId = "SYSTEM",
                Severity = ValidationSeverity.Error,
                Message = $"Validation failed: {ex.Message}"
            });
        }

        stopwatch.Stop();
        result.Duration = stopwatch.Elapsed;
        Results.Add(result);
        return result;
    }

    /// <summary>Clears all stored results.</summary>
    public void ClearResults() => Results.Clear();
}
