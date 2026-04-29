namespace ZugferdValidator.Domain.Rules;

/// <summary>
/// Constants for EN 16931 business rule identifiers.
/// </summary>
public static class RuleIdentifiers
{
    // --- Mandatory fields ---
    public const string BR_01 = "BR-01";   // Invoice number is mandatory
    public const string BR_02 = "BR-02";   // Invoice issue date is mandatory
    public const string BR_05 = "BR-05";   // Invoice currency code is mandatory
    public const string BR_06 = "BR-06";   // Seller name is mandatory
    public const string BR_07 = "BR-07";   // Buyer name is mandatory

    // --- Cross-field calculations ---
    public const string BR_CO_10 = "BR-CO-10"; // Sum of line amounts = Line total
    public const string BR_CO_13 = "BR-CO-13"; // Grand total = Line total + Tax total
    public const string BR_CO_14 = "BR-CO-14"; // Tax amount = Taxable amount × rate
    public const string BR_CO_25 = "BR-CO-25"; // Due date >= Issue date

    // --- Code lists ---
    public const string BR_CL_04 = "BR-CL-04"; // Currency code must be ISO 4217

    // --- German-specific (DE) ---
    public const string BR_DE_19 = "BR-DE-19"; // IBAN format
    public const string BR_DE_VAT = "BR-DE-VAT"; // VAT number format

    // --- XSD schema ---
    public const string XSD = "XSD";
}
