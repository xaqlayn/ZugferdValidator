using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using ZugferdValidator.Domain.Models;
using ZugferdValidator.Domain.Rules;
using ZugferdValidator.Infrastructure.Validation.Rules;

namespace ZugferdValidator.Tests;

/// <summary>
/// Tests for individual business validation rules.
/// </summary>
public class BusinessRuleTests
{
    // --- MandatoryFieldsRule ---

    [Fact]
    public void MandatoryFields_ValidInvoice_NoErrors()
    {
        var rule = new MandatoryFieldsRule();
        var invoice = CreateValidInvoice();

        var issues = rule.Validate(invoice).ToList();
        issues.Should().BeEmpty();
    }

    [Fact]
    public void MandatoryFields_MissingInvoiceNumber_Error()
    {
        var rule = new MandatoryFieldsRule();
        var invoice = CreateValidInvoice();
        invoice.InvoiceNumber = "";

        var issues = rule.Validate(invoice).ToList();
        issues.Should().ContainSingle(i => i.RuleId == RuleIdentifiers.BR_01);
    }

    [Fact]
    public void MandatoryFields_MissingSellerName_Error()
    {
        var rule = new MandatoryFieldsRule();
        var invoice = CreateValidInvoice();
        invoice.SellerName = "";

        var issues = rule.Validate(invoice).ToList();
        issues.Should().ContainSingle(i => i.RuleId == RuleIdentifiers.BR_06);
    }

    // --- TotalAmountRule ---

    [Fact]
    public void TotalAmount_ConsistentTotals_NoErrors()
    {
        var rule = new TotalAmountRule();
        var invoice = CreateValidInvoice();

        var issues = rule.Validate(invoice).ToList();
        issues.Should().BeEmpty();
    }

    [Fact]
    public void TotalAmount_MismatchedGrandTotal_Error()
    {
        var rule = new TotalAmountRule();
        var invoice = CreateValidInvoice();
        invoice.GrandTotalAmount = 9999.99m; // Wrong!

        var issues = rule.Validate(invoice).ToList();
        issues.Should().Contain(i => i.RuleId == RuleIdentifiers.BR_CO_13);
    }

    [Fact]
    public void TotalAmount_MismatchedLineTotal_Error()
    {
        var rule = new TotalAmountRule();
        var invoice = CreateValidInvoice();
        invoice.LineTotalAmount = 500.00m; // Doesn't match line items sum of 1000

        var issues = rule.Validate(invoice).ToList();
        issues.Should().Contain(i => i.RuleId == RuleIdentifiers.BR_CO_10);
    }

    // --- IbanFormatRule ---

    [Fact]
    public void Iban_ValidGermanIban_NoErrors()
    {
        var rule = new IbanFormatRule();
        var invoice = CreateValidInvoice();
        invoice.PaymentIban = "DE89370400440532013000";

        var issues = rule.Validate(invoice).ToList();
        issues.Should().BeEmpty();
    }

    [Fact]
    public void Iban_InvalidFormat_Error()
    {
        var rule = new IbanFormatRule();
        var invoice = CreateValidInvoice();
        invoice.PaymentIban = "INVALID_IBAN";

        var issues = rule.Validate(invoice).ToList();
        issues.Should().NotBeEmpty();
        issues.First().RuleId.Should().Be(RuleIdentifiers.BR_DE_19);
    }

    [Fact]
    public void Iban_WrongLength_Error()
    {
        var rule = new IbanFormatRule();
        var invoice = CreateValidInvoice();
        invoice.PaymentIban = "DE8937040044"; // Too short for DE (should be 22)

        var issues = rule.Validate(invoice).ToList();
        issues.Should().NotBeEmpty();
    }

    [Fact]
    public void Iban_EmptyIban_NoErrors()
    {
        var rule = new IbanFormatRule();
        var invoice = CreateValidInvoice();
        invoice.PaymentIban = "";

        var issues = rule.Validate(invoice).ToList();
        issues.Should().BeEmpty(); // IBAN is optional
    }

    // --- VatNumberRule ---

    [Fact]
    public void Vat_ValidGermanVat_NoErrors()
    {
        var rule = new VatNumberRule();
        var invoice = CreateValidInvoice();
        invoice.SellerVatId = "DE123456789";

        var issues = rule.Validate(invoice).ToList();
        issues.Should().BeEmpty();
    }

    [Fact]
    public void Vat_InvalidFormat_Error()
    {
        var rule = new VatNumberRule();
        var invoice = CreateValidInvoice();
        invoice.SellerVatId = "INVALID_VAT";

        var issues = rule.Validate(invoice).ToList();
        issues.Should().NotBeEmpty();
    }

    // --- DateConsistencyRule ---

    [Fact]
    public void Date_DueDateAfterIssueDate_NoErrors()
    {
        var rule = new DateConsistencyRule();
        var invoice = CreateValidInvoice();

        var issues = rule.Validate(invoice).ToList();
        issues.Should().BeEmpty();
    }

    [Fact]
    public void Date_DueDateBeforeIssueDate_Error()
    {
        var rule = new DateConsistencyRule();
        var invoice = CreateValidInvoice();
        invoice.DueDate = invoice.IssueDate!.Value.AddDays(-10);

        var issues = rule.Validate(invoice).ToList();
        issues.Should().Contain(i => i.RuleId == RuleIdentifiers.BR_CO_25);
    }

    // --- CurrencyCodeRule ---

    [Fact]
    public void Currency_ValidEur_NoErrors()
    {
        var rule = new CurrencyCodeRule();
        var invoice = CreateValidInvoice();

        var issues = rule.Validate(invoice).ToList();
        issues.Should().BeEmpty();
    }

    [Fact]
    public void Currency_InvalidCode_Error()
    {
        var rule = new CurrencyCodeRule();
        var invoice = CreateValidInvoice();
        invoice.CurrencyCode = "XYZ";

        var issues = rule.Validate(invoice).ToList();
        issues.Should().ContainSingle(i => i.RuleId == RuleIdentifiers.BR_CL_04);
    }

    // --- Helper ---

    private static Invoice CreateValidInvoice() => new()
    {
        InvoiceNumber = "INV-2024-001",
        TypeCode = "380",
        IssueDate = new DateTime(2024, 3, 15),
        DueDate = new DateTime(2024, 4, 15),
        CurrencyCode = "EUR",
        SellerName = "Siemens AG",
        SellerVatId = "DE123456789",
        BuyerName = "topfact GmbH",
        BuyerVatId = "DE987654321",
        PaymentIban = "DE89370400440532013000",
        LineTotalAmount = 1000.00m,
        TaxTotalAmount = 190.00m,
        GrandTotalAmount = 1190.00m,
        DuePayableAmount = 1190.00m,
        LineItems = new()
        {
            new() { LineId = "1", Description = "Services", Quantity = 2, UnitPrice = 500, NetAmount = 1000, TaxRatePercent = 19 }
        }
    };
}
