using System.Globalization;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ZugferdValidator.Domain.Interfaces;
using ZugferdValidator.Domain.Models;

namespace ZugferdValidator.Infrastructure.Parsing;

/// <summary>
/// Parses UN/CEFACT Cross Industry Invoice (CII) XML into the Invoice domain model.
/// Handles the namespace structure of ZUGFeRD 2.x / Factur-X.
/// </summary>
public class CiiInvoiceParser : IInvoiceParser
{
    private readonly ILogger<CiiInvoiceParser> _logger;

    // CII XML namespaces
    private static readonly XNamespace Rsm = "urn:un:unece:uncefact:data:standard:CrossIndustryInvoice:100";
    private static readonly XNamespace Ram = "urn:un:unece:uncefact:data:standard:ReusableAggregateBusinessInformationEntity:100";
    private static readonly XNamespace Qdt = "urn:un:unece:uncefact:data:standard:QualifiedDataType:100";
    private static readonly XNamespace Udt = "urn:un:unece:uncefact:data:standard:UnqualifiedDataType:100";

    public CiiInvoiceParser(ILogger<CiiInvoiceParser> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public Invoice Parse(string xml)
    {
        var doc = XDocument.Parse(xml);
        var invoice = new Invoice { RawXml = xml };

        var root = doc.Root;
        if (root == null)
            throw new InvalidOperationException("XML document has no root element");

        // ExchangedDocumentContext (header area)
        var exchangedDocument = root.Element(Rsm + "ExchangedDocument");
        if (exchangedDocument != null)
        {
            invoice.InvoiceNumber = GetValue(exchangedDocument, Ram + "ID") ?? "";
            invoice.TypeCode = GetValue(exchangedDocument, Ram + "TypeCode") ?? "";

            // Issue date
            var issueDateElement = exchangedDocument
                .Element(Ram + "IssueDateTime")?
                .Element(Udt + "DateTimeString");
            invoice.IssueDate = ParseCiiDate(issueDateElement);
        }

        // SupplyChainTradeTransaction — the main content area
        var transaction = root.Element(Rsm + "SupplyChainTradeTransaction");
        if (transaction == null)
        {
            _logger.LogWarning("No SupplyChainTradeTransaction element found");
            return invoice;
        }

        // --- Trade Agreement (seller, buyer) ---
        var agreement = transaction.Element(Ram + "ApplicableHeaderTradeAgreement");
        if (agreement != null)
        {
            ParseTradeParties(agreement, invoice);
        }

        // --- Trade Settlement (payment, totals) ---
        var settlement = transaction.Element(Ram + "ApplicableHeaderTradeSettlement");
        if (settlement != null)
        {
            ParseSettlement(settlement, invoice);
        }

        // --- Trade Delivery (dates) ---
        var delivery = transaction.Element(Ram + "ApplicableHeaderTradeDelivery");
        // (optional — delivery date info)

        // --- Line Items ---
        var lineItems = transaction.Elements(Ram + "IncludedSupplyChainTradeLineItem");
        int lineIndex = 0;
        foreach (var lineElement in lineItems)
        {
            var lineItem = ParseLineItem(lineElement, lineIndex);
            invoice.LineItems.Add(lineItem);
            lineIndex++;
        }

        _logger.LogInformation("Parsed invoice {Number}: {LineCount} line items, total {GrandTotal}",
            invoice.InvoiceNumber, invoice.LineItems.Count, invoice.GrandTotalAmount);

        return invoice;
    }

    private void ParseTradeParties(XElement agreement, Invoice invoice)
    {
        // Seller
        var seller = agreement.Element(Ram + "SellerTradeParty");
        if (seller != null)
        {
            invoice.SellerName = GetValue(seller, Ram + "Name") ?? "";
            var sellerTaxReg = seller.Elements(Ram + "SpecifiedTaxRegistration")
                .FirstOrDefault(e => GetAttribute(e.Element(Ram + "ID"), "schemeID") == "VA");
            invoice.SellerVatId = GetValue(sellerTaxReg, Ram + "ID") ?? "";

            var sellerAddress = seller.Element(Ram + "PostalTradeAddress");
            invoice.SellerCountryCode = GetValue(sellerAddress, Ram + "CountryID") ?? "";
        }

        // Buyer
        var buyer = agreement.Element(Ram + "BuyerTradeParty");
        if (buyer != null)
        {
            invoice.BuyerName = GetValue(buyer, Ram + "Name") ?? "";
            var buyerTaxReg = buyer.Elements(Ram + "SpecifiedTaxRegistration")
                .FirstOrDefault(e => GetAttribute(e.Element(Ram + "ID"), "schemeID") == "VA");
            invoice.BuyerVatId = GetValue(buyerTaxReg, Ram + "ID") ?? "";
        }
    }

    private void ParseSettlement(XElement settlement, Invoice invoice)
    {
        // Currency
        invoice.CurrencyCode = GetValue(settlement, Ram + "InvoiceCurrencyCode") ?? "";

        // Payment means
        var paymentMeans = settlement.Element(Ram + "SpecifiedTradeSettlementPaymentMeans");
        if (paymentMeans != null)
        {
            invoice.PaymentMeansCode = GetValue(paymentMeans, Ram + "TypeCode") ?? "";

            var account = paymentMeans.Element(Ram + "PayeePartyCreditorFinancialAccount");
            invoice.PaymentIban = GetValue(account, Ram + "IBANID") ?? "";

            var institution = paymentMeans.Element(Ram + "PayeeSpecifiedCreditorFinancialInstitution");
            invoice.PaymentBic = GetValue(institution, Ram + "BICID") ?? "";
        }

        // Tax totals
        var taxTotal = settlement.Element(Ram + "SpecifiedTradeSettlementHeaderMonetarySummation");
        if (taxTotal != null)
        {
            invoice.LineTotalAmount = GetDecimal(taxTotal, Ram + "LineTotalAmount");
            invoice.TaxTotalAmount = GetDecimal(taxTotal, Ram + "TaxTotalAmount");
            invoice.GrandTotalAmount = GetDecimal(taxTotal, Ram + "GrandTotalAmount");
            invoice.DuePayableAmount = GetDecimal(taxTotal, Ram + "DuePayableAmount");
            invoice.PrepaidAmount = GetDecimal(taxTotal, Ram + "TotalPrepaidAmount");
        }

        // Due date from payment terms
        var paymentTerms = settlement.Element(Ram + "SpecifiedTradePaymentTerms");
        if (paymentTerms != null)
        {
            var dueDateElement = paymentTerms
                .Element(Ram + "DueDateDateTime")?
                .Element(Udt + "DateTimeString");
            invoice.DueDate = ParseCiiDate(dueDateElement);
        }
    }

    private InvoiceLineItem ParseLineItem(XElement lineElement, int index)
    {
        var item = new InvoiceLineItem();

        // Line ID
        var docLine = lineElement.Element(Ram + "AssociatedDocumentLineDocument");
        item.LineId = GetValue(docLine, Ram + "LineID") ?? (index + 1).ToString();

        // Product info
        var product = lineElement.Element(Ram + "SpecifiedTradeProduct");
        item.Description = GetValue(product, Ram + "Name") ?? "";

        // Line trade agreement (pricing)
        var lineAgreement = lineElement.Element(Ram + "SpecifiedLineTradeAgreement");
        var netPrice = lineAgreement?.Element(Ram + "NetPriceProductTradePrice");
        item.UnitPrice = GetDecimal(netPrice, Ram + "ChargeAmount");

        // Line trade delivery (quantity)
        var lineDelivery = lineElement.Element(Ram + "SpecifiedLineTradeDelivery");
        var billedQty = lineDelivery?.Element(Ram + "BilledQuantity");
        if (billedQty != null)
        {
            item.Quantity = ParseDecimalSafe(billedQty.Value);
            item.UnitCode = billedQty.Attribute("unitCode")?.Value ?? "";
        }

        // Line trade settlement (net amount, tax)
        var lineSettlement = lineElement.Element(Ram + "SpecifiedLineTradeSettlement");

        var lineTax = lineSettlement?.Element(Ram + "ApplicableTradeTax");
        item.TaxCategoryCode = GetValue(lineTax, Ram + "CategoryCode") ?? "";
        item.TaxRatePercent = GetDecimal(lineTax, Ram + "RateApplicablePercent");

        var lineSummation = lineSettlement?.Element(Ram + "SpecifiedTradeSettlementLineMonetarySummation");
        item.NetAmount = GetDecimal(lineSummation, Ram + "LineTotalAmount");

        return item;
    }

    // --- Helper methods ---

    private static string? GetValue(XElement? parent, XName elementName)
    {
        return parent?.Element(elementName)?.Value;
    }

    private static string? GetAttribute(XElement? element, string attributeName)
    {
        return element?.Attribute(attributeName)?.Value;
    }

    private static decimal GetDecimal(XElement? parent, XName elementName)
    {
        var value = parent?.Element(elementName)?.Value;
        return ParseDecimalSafe(value);
    }

    private static decimal ParseDecimalSafe(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return 0m;
        return decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result)
            ? result : 0m;
    }

    private static DateTime? ParseCiiDate(XElement? dateElement)
    {
        if (dateElement == null) return null;

        var format = dateElement.Attribute("format")?.Value ?? "102";
        var value = dateElement.Value;

        return format switch
        {
            "102" => DateTime.TryParseExact(value, "yyyyMMdd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var d102) ? d102 : null,
            "610" => DateTime.TryParseExact(value, "yyyyMM", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var d610) ? d610 : null,
            _ => DateTime.TryParse(value, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var dAny) ? dAny : null
        };
    }
}
