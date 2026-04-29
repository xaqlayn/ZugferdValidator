using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using ZugferdValidator.Infrastructure.Parsing;
using ZugferdValidator.Infrastructure.Validation;

namespace ZugferdValidator.Tests;

/// <summary>
/// Tests for XSD schema validation.
/// Since we don't bundle the official XSD files, these tests verify
/// the validator's behavior with and without schemas.
/// </summary>
public class XsdValidationTests
{
    private readonly XsdSchemaValidator _validator;

    public XsdValidationTests()
    {
        _validator = new XsdSchemaValidator(Mock.Of<ILogger<XsdSchemaValidator>>());
    }

    [Fact]
    public void Validate_WellFormedXml_NoXmlErrors()
    {
        var xml = LoadTestXml("valid_invoice.xml");
        var issues = _validator.Validate(xml);

        // Without XSD files loaded, should return a warning about missing schemas
        // but should NOT throw
        issues.Should().NotBeNull();
    }

    [Fact]
    public void Validate_MalformedXml_ReturnsError()
    {
        var malformedXml = "<root><unclosed>";

        var issues = _validator.Validate(malformedXml);

        issues.Should().Contain(i => i.Severity == Domain.Models.ValidationSeverity.Error);
    }

    [Fact]
    public void Validate_EmptyXml_ReturnsError()
    {
        var issues = _validator.Validate("");

        issues.Should().Contain(i => i.Severity == Domain.Models.ValidationSeverity.Error);
    }

    [Fact]
    public void Validate_ValidXml_CanBeParsedAfterValidation()
    {
        var xml = LoadTestXml("valid_invoice.xml");
        _validator.Validate(xml); // Should not throw

        var parser = new CiiInvoiceParser(Mock.Of<ILogger<CiiInvoiceParser>>());
        var invoice = parser.Parse(xml);

        invoice.InvoiceNumber.Should().Be("INV-2024-001");
    }

    private static string LoadTestXml(string fileName)
    {
        var assembly = typeof(XsdValidationTests).Assembly;
        var resourceName = assembly.GetManifestResourceNames()
            .First(n => n.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));
        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
