using ZugferdValidator.Domain.Models;
using ZugferdValidator.Domain.Rules;

namespace ZugferdValidator.Infrastructure.Validation.Rules;

/// <summary>
/// BR-01, BR-02, BR-05, BR-06, BR-07: Checks that mandatory fields are present.
/// </summary>
public class MandatoryFieldsRule : IValidationRule
{
    public string RuleId => "BR-01..07";
    public string Description => "Mandatory fields must be present";
    public ValidationSeverity Severity => ValidationSeverity.Error;

    public IEnumerable<ValidationIssue> Validate(Invoice invoice)
    {
        if (string.IsNullOrWhiteSpace(invoice.InvoiceNumber))
        {
            yield return new ValidationIssue
            {
                RuleId = RuleIdentifiers.BR_01,
                Severity = ValidationSeverity.Error,
                Message = "Invoice number (BT-1) is mandatory",
                Field = "ExchangedDocument/ID"
            };
        }

        if (invoice.IssueDate == null)
        {
            yield return new ValidationIssue
            {
                RuleId = RuleIdentifiers.BR_02,
                Severity = ValidationSeverity.Error,
                Message = "Invoice issue date (BT-2) is mandatory",
                Field = "ExchangedDocument/IssueDateTime"
            };
        }

        if (string.IsNullOrWhiteSpace(invoice.CurrencyCode))
        {
            yield return new ValidationIssue
            {
                RuleId = RuleIdentifiers.BR_05,
                Severity = ValidationSeverity.Error,
                Message = "Invoice currency code (BT-5) is mandatory",
                Field = "InvoiceCurrencyCode"
            };
        }

        if (string.IsNullOrWhiteSpace(invoice.SellerName))
        {
            yield return new ValidationIssue
            {
                RuleId = RuleIdentifiers.BR_06,
                Severity = ValidationSeverity.Error,
                Message = "Seller name (BT-27) is mandatory",
                Field = "SellerTradeParty/Name"
            };
        }

        if (string.IsNullOrWhiteSpace(invoice.BuyerName))
        {
            yield return new ValidationIssue
            {
                RuleId = RuleIdentifiers.BR_07,
                Severity = ValidationSeverity.Error,
                Message = "Buyer name (BT-44) is mandatory",
                Field = "BuyerTradeParty/Name"
            };
        }
    }
}
