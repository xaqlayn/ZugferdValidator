using ZugferdValidator.Domain.Models;

namespace ZugferdValidator.Domain.Interfaces;

/// <summary>
/// Validates XML against the official ZUGFeRD/CII XSD schemas.
/// </summary>
public interface ISchemaValidator
{
    /// <summary>
    /// Validates the given XML against the ZUGFeRD XSD schemas.
    /// </summary>
    /// <param name="xml">The CII XML string to validate.</param>
    /// <returns>A list of schema validation issues (empty if valid).</returns>
    IReadOnlyList<ValidationIssue> Validate(string xml);
}
