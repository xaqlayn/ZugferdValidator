namespace ZugferdValidator.Domain.Models;

/// <summary>
/// Severity level for a validation issue.
/// </summary>
public enum ValidationSeverity
{
    /// <summary>Informational note — does not affect validity.</summary>
    Info,

    /// <summary>Warning — potential issue but invoice may still be processed.</summary>
    Warning,

    /// <summary>Error — invoice does not comply with the standard.</summary>
    Error
}
