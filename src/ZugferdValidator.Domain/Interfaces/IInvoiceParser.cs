using ZugferdValidator.Domain.Models;

namespace ZugferdValidator.Domain.Interfaces;

/// <summary>
/// Parses ZUGFeRD/Factur-X CII XML into an Invoice model.
/// </summary>
public interface IInvoiceParser
{
    /// <summary>
    /// Parses the CII XML string into a structured Invoice model.
    /// </summary>
    /// <param name="xml">The raw CII XML string.</param>
    /// <returns>The parsed invoice.</returns>
    Invoice Parse(string xml);
}
