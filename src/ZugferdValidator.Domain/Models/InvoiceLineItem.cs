namespace ZugferdValidator.Domain.Models;

/// <summary>
/// Represents a single line item within an invoice.
/// </summary>
public class InvoiceLineItem
{
    /// <summary>
    /// Line item identifier (e.g., "1", "2").
    /// </summary>
    public string LineId { get; set; } = string.Empty;

    /// <summary>
    /// Description of the goods or service.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Quantity of items.
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// Unit of measure code (e.g., "C62" for pieces, "KGM" for kilograms).
    /// </summary>
    public string UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// Net price per unit (exclusive of tax).
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Net amount for this line (Quantity × UnitPrice, before tax).
    /// </summary>
    public decimal NetAmount { get; set; }

    /// <summary>
    /// Tax rate (percentage) applicable to this line item.
    /// </summary>
    public decimal TaxRatePercent { get; set; }

    /// <summary>
    /// Tax category code (e.g., "S" for standard, "Z" for zero-rated).
    /// </summary>
    public string TaxCategoryCode { get; set; } = string.Empty;

    /// <summary>
    /// Whether this line item has passed all validation rules.
    /// </summary>
    public bool IsValid { get; set; } = true;

    /// <summary>
    /// Validation issues specific to this line item.
    /// </summary>
    public List<ValidationIssue> Issues { get; set; } = new();
}
