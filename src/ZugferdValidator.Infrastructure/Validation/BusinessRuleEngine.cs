using Microsoft.Extensions.Logging;
using ZugferdValidator.Domain.Interfaces;
using ZugferdValidator.Domain.Models;
using ZugferdValidator.Domain.Rules;

namespace ZugferdValidator.Infrastructure.Validation;

/// <summary>
/// Runs all registered IValidationRule implementations against a parsed invoice.
/// </summary>
public class BusinessRuleEngine : IBusinessRuleValidator
{
    private readonly IEnumerable<IValidationRule> _rules;
    private readonly ILogger<BusinessRuleEngine> _logger;

    public BusinessRuleEngine(IEnumerable<IValidationRule> rules, ILogger<BusinessRuleEngine> logger)
    {
        _rules = rules;
        _logger = logger;
    }

    /// <inheritdoc />
    public IReadOnlyList<ValidationIssue> Validate(Invoice invoice)
    {
        var allIssues = new List<ValidationIssue>();

        foreach (var rule in _rules)
        {
            try
            {
                var issues = rule.Validate(invoice).ToList();
                if (issues.Count > 0)
                {
                    _logger.LogDebug("Rule {RuleId} ({Description}) found {Count} issues",
                        rule.RuleId, rule.Description, issues.Count);
                }
                allIssues.AddRange(issues);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Rule {RuleId} threw an exception", rule.RuleId);
                allIssues.Add(new ValidationIssue
                {
                    RuleId = rule.RuleId,
                    Severity = ValidationSeverity.Error,
                    Message = $"Rule execution failed: {ex.Message}"
                });
            }
        }

        _logger.LogInformation("Business rule validation complete: {ErrorCount} errors, {WarnCount} warnings from {RuleCount} rules",
            allIssues.Count(i => i.Severity == ValidationSeverity.Error),
            allIssues.Count(i => i.Severity == ValidationSeverity.Warning),
            _rules.Count());

        return allIssues;
    }
}
