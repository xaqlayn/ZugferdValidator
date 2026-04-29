using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.Extensions.Logging;
using ZugferdValidator.Domain.Interfaces;
using ZugferdValidator.Domain.Models;
using ZugferdValidator.Domain.Rules;

namespace ZugferdValidator.Infrastructure.Validation;

/// <summary>
/// Validates ZUGFeRD/CII XML against the official XSD schemas.
/// Schemas are loaded from embedded resources or file paths.
/// </summary>
public class XsdSchemaValidator : ISchemaValidator
{
    private readonly ILogger<XsdSchemaValidator> _logger;
    private XmlSchemaSet? _schemaSet;

    public XsdSchemaValidator(ILogger<XsdSchemaValidator> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public IReadOnlyList<ValidationIssue> Validate(string xml)
    {
        var issues = new List<ValidationIssue>();

        try
        {
            // Try to load schemas — if not available, skip XSD validation with a warning
            var schemaSet = GetOrLoadSchemas();
            if (schemaSet == null || schemaSet.Count == 0)
            {
                _logger.LogWarning("No XSD schemas loaded — skipping schema validation. " +
                    "Place ZUGFeRD XSD files in the Schemas directory.");
                issues.Add(new ValidationIssue
                {
                    RuleId = RuleIdentifiers.XSD,
                    Severity = ValidationSeverity.Warning,
                    Message = "XSD schema files not found. Schema validation was skipped. " +
                              "Download the official ZUGFeRD XSD from ferd-net.de and place them in the Schemas directory."
                });
                return issues;
            }

            var doc = XDocument.Parse(xml);

            doc.Validate(schemaSet, (sender, e) =>
            {
                issues.Add(new ValidationIssue
                {
                    RuleId = RuleIdentifiers.XSD,
                    Severity = e.Severity == XmlSeverityType.Error
                        ? ValidationSeverity.Error
                        : ValidationSeverity.Warning,
                    Message = e.Message,
                    Field = (sender as XElement)?.Name.LocalName
                        ?? (sender as XAttribute)?.Name.LocalName
                });
            });

            if (issues.Count == 0)
            {
                _logger.LogInformation("XSD validation passed");
            }
            else
            {
                _logger.LogWarning("XSD validation found {Count} issues", issues.Count);
            }
        }
        catch (XmlException ex)
        {
            _logger.LogError(ex, "XML is not well-formed");
            issues.Add(new ValidationIssue
            {
                RuleId = RuleIdentifiers.XSD,
                Severity = ValidationSeverity.Error,
                Message = $"XML is not well-formed: {ex.Message}"
            });
        }

        return issues;
    }

    private XmlSchemaSet? GetOrLoadSchemas()
    {
        if (_schemaSet != null) return _schemaSet;

        _schemaSet = new XmlSchemaSet();

        // Try to load from embedded resources
        var assembly = typeof(XsdSchemaValidator).Assembly;
        var xsdResources = assembly.GetManifestResourceNames()
            .Where(n => n.EndsWith(".xsd", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (xsdResources.Count > 0)
        {
            foreach (var resourceName in xsdResources)
            {
                using var stream = assembly.GetManifestResourceStream(resourceName);
                if (stream != null)
                {
                    _schemaSet.Add(null, XmlReader.Create(stream));
                    _logger.LogDebug("Loaded XSD schema: {Name}", resourceName);
                }
            }
            _logger.LogInformation("Loaded {Count} XSD schema files from embedded resources", xsdResources.Count);
        }
        else
        {
            _logger.LogWarning("No embedded XSD schema files found");
        }

        return _schemaSet;
    }
}
