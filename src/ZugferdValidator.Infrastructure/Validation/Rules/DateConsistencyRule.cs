using ZugferdValidator.Domain.Models;
using ZugferdValidator.Domain.Rules;

namespace ZugferdValidator.Infrastructure.Validation.Rules;

/// <summary>
/// BR-CO-25: Validates date consistency — issue date should not be after due date.
/// </summary>
public class DateConsistencyRule : IValidationRule
{
    public string RuleId => RuleIdentifiers.BR_CO_25;
    public string Description => "Invoice dates must be consistent";
    public ValidationSeverity Severity => ValidationSeverity.Error;

    public IEnumerable<ValidationIssue> Validate(Invoice invoice)
    {
        // Issue date must not be in the far future (more than 30 days)
        if (invoice.IssueDate.HasValue && invoice.IssueDate.Value > DateTime.Today.AddDays(30))
        {
            yield return new ValidationIssue
            {
                RuleId = RuleId,
                Severity = ValidationSeverity.Warning,
                Message = $"Invoice issue date ({invoice.IssueDate:yyyy-MM-dd}) is more than 30 days in the future",
                Field = "IssueDateTime",
                ActualValue = invoice.IssueDate?.ToString("yyyy-MM-dd")
            };
        }

        // Due date must not be before issue date
        if (invoice.IssueDate.HasValue && invoice.DueDate.HasValue)
        {
            if (invoice.DueDate.Value < invoice.IssueDate.Value)
            {
                yield return new ValidationIssue
                {
                    RuleId = RuleId,
                    Severity = ValidationSeverity.Error,
                    Message = $"Due date ({invoice.DueDate:yyyy-MM-dd}) is before issue date ({invoice.IssueDate:yyyy-MM-dd})",
                    Field = "DueDateDateTime",
                    ExpectedValue = $">= {invoice.IssueDate:yyyy-MM-dd}",
                    ActualValue = invoice.DueDate?.ToString("yyyy-MM-dd")
                };
            }
        }
    }
}
