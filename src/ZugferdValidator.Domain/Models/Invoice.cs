namespace ZugferdValidator.Domain.Models;

/// <summary>
/// Represents a parsed ZUGFeRD/Factur-X invoice extracted from CII XML.
/// Maps to the key fields of the UN/CEFACT Cross Industry Invoice.
/// </summary>
public class Invoice
{
    // --- Document Header ---

    /// <summary>Invoice number (BT-1).</summary>
    public string InvoiceNumber { get; set; } = string.Empty;

    /// <summary>Type code (e.g., "380" for commercial invoice, "381" for credit note).</summary>
    public string TypeCode { get; set; } = string.Empty;

    /// <summary>Invoice issue date (BT-2).</summary>
    public DateTime? IssueDate { get; set; }

    /// <summary>Payment due date (BT-9).</summary>
    public DateTime? DueDate { get; set; }

    /// <summary>Invoice currency code — ISO 4217 (BT-5).</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    // --- Seller (BG-4) ---

    /// <summary>Seller/supplier name (BT-27).</summary>
    public string SellerName { get; set; } = string.Empty;

    /// <summary>Seller VAT identifier (BT-31).</summary>
    public string SellerVatId { get; set; } = string.Empty;

    /// <summary>Seller postal address country code (BT-40).</summary>
    public string SellerCountryCode { get; set; } = string.Empty;

    // --- Buyer (BG-7) ---

    /// <summary>Buyer/customer name (BT-44).</summary>
    public string BuyerName { get; set; } = string.Empty;

    /// <summary>Buyer VAT identifier (BT-48).</summary>
    public string BuyerVatId { get; set; } = string.Empty;

    // --- Payment (BG-16) ---

    /// <summary>IBAN of the payment account (BT-84).</summary>
    public string PaymentIban { get; set; } = string.Empty;

    /// <summary>BIC/SWIFT code (BT-86).</summary>
    public string PaymentBic { get; set; } = string.Empty;

    /// <summary>Payment means type code (e.g., "58" for SEPA transfer).</summary>
    public string PaymentMeansCode { get; set; } = string.Empty;

    // --- Monetary Totals (BG-22) ---

    /// <summary>Sum of all line item net amounts (BT-106).</summary>
    public decimal LineTotalAmount { get; set; }

    /// <summary>Total tax amount (BT-110).</summary>
    public decimal TaxTotalAmount { get; set; }

    /// <summary>Invoice total with tax (BT-112). Should equal LineTotalAmount + TaxTotalAmount.</summary>
    public decimal GrandTotalAmount { get; set; }

    /// <summary>Amount due for payment (BT-115).</summary>
    public decimal DuePayableAmount { get; set; }

    /// <summary>Prepaid amount (BT-113).</summary>
    public decimal PrepaidAmount { get; set; }

    // --- Line Items (BG-25) ---

    /// <summary>Invoice line items.</summary>
    public List<InvoiceLineItem> LineItems { get; set; } = new();

    // --- Raw XML ---

    /// <summary>The original extracted XML string for reference.</summary>
    public string? RawXml { get; set; }
}
