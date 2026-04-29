using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using ZugferdValidator.Infrastructure.Parsing;

namespace ZugferdValidator.Tests;

/// <summary>
/// Tests for the CII Invoice Parser.
/// </summary>
public class InvoiceParserTests
{
    private readonly CiiInvoiceParser _parser;

    public InvoiceParserTests()
    {
        _parser = new CiiInvoiceParser(Mock.Of<ILogger<CiiInvoiceParser>>());
    }

    private static string LoadTestXml(string fileName)
    {
        var assembly = typeof(InvoiceParserTests).Assembly;
        var resourceName = assembly.GetManifestResourceNames()
            .First(n => n.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));
        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    [Fact]
    public void Parse_ValidInvoice_ExtractsInvoiceNumber()
    {
        var xml = LoadTestXml("valid_invoice.xml");
        var invoice = _parser.Parse(xml);

        invoice.InvoiceNumber.Should().Be("INV-2024-001");
    }

    [Fact]
    public void Parse_ValidInvoice_ExtractsTypeCode()
    {
        var xml = LoadTestXml("valid_invoice.xml");
        var invoice = _parser.Parse(xml);

        invoice.TypeCode.Should().Be("380");
    }

    [Fact]
    public void Parse_ValidInvoice_ExtractsIssueDate()
    {
        var xml = LoadTestXml("valid_invoice.xml");
        var invoice = _parser.Parse(xml);

        invoice.IssueDate.Should().Be(new DateTime(2024, 3, 15));
    }

    [Fact]
    public void Parse_ValidInvoice_ExtractsSellerInfo()
    {
        var xml = LoadTestXml("valid_invoice.xml");
        var invoice = _parser.Parse(xml);

        invoice.SellerName.Should().Be("Siemens AG");
        invoice.SellerVatId.Should().Be("DE123456789");
        invoice.SellerCountryCode.Should().Be("DE");
    }

    [Fact]
    public void Parse_ValidInvoice_ExtractsBuyerInfo()
    {
        var xml = LoadTestXml("valid_invoice.xml");
        var invoice = _parser.Parse(xml);

        invoice.BuyerName.Should().Be("topfact GmbH");
        invoice.BuyerVatId.Should().Be("DE987654321");
    }

    [Fact]
    public void Parse_ValidInvoice_ExtractsMonetaryTotals()
    {
        var xml = LoadTestXml("valid_invoice.xml");
        var invoice = _parser.Parse(xml);

        invoice.LineTotalAmount.Should().Be(1000.00m);
        invoice.TaxTotalAmount.Should().Be(190.00m);
        invoice.GrandTotalAmount.Should().Be(1190.00m);
        invoice.DuePayableAmount.Should().Be(1190.00m);
    }

    [Fact]
    public void Parse_ValidInvoice_ExtractsLineItems()
    {
        var xml = LoadTestXml("valid_invoice.xml");
        var invoice = _parser.Parse(xml);

        invoice.LineItems.Should().HaveCount(1);
        invoice.LineItems[0].LineId.Should().Be("1");
        invoice.LineItems[0].Description.Should().Be("Engineering Services Q1 2024");
        invoice.LineItems[0].Quantity.Should().Be(2);
        invoice.LineItems[0].UnitPrice.Should().Be(500.00m);
        invoice.LineItems[0].NetAmount.Should().Be(1000.00m);
        invoice.LineItems[0].TaxRatePercent.Should().Be(19.00m);
    }

    [Fact]
    public void Parse_ValidInvoice_ExtractsPaymentInfo()
    {
        var xml = LoadTestXml("valid_invoice.xml");
        var invoice = _parser.Parse(xml);

        invoice.PaymentIban.Should().Be("DE89370400440532013000");
        invoice.CurrencyCode.Should().Be("EUR");
        invoice.PaymentMeansCode.Should().Be("58");
    }

    [Fact]
    public void Parse_ValidInvoice_ExtractsDueDate()
    {
        var xml = LoadTestXml("valid_invoice.xml");
        var invoice = _parser.Parse(xml);

        invoice.DueDate.Should().Be(new DateTime(2024, 4, 15));
    }

    [Fact]
    public void Parse_InvalidInvoice_HandlesEmptyFields()
    {
        var xml = LoadTestXml("invalid_invoice.xml");
        var invoice = _parser.Parse(xml);

        invoice.InvoiceNumber.Should().BeEmpty();
        invoice.BuyerName.Should().BeEmpty();
    }
}
