namespace ZugferdValidator.Domain.Interfaces;

/// <summary>
/// Extracts the embedded XML invoice data from a ZUGFeRD/Factur-X PDF.
/// </summary>
public interface IXmlExtractor
{
    /// <summary>
    /// Extracts the factur-x.xml (or ZUGFeRD-invoice.xml) from a PDF stream.
    /// </summary>
    /// <param name="pdfStream">The PDF file stream.</param>
    /// <returns>The extracted XML string, or null if no embedded XML was found.</returns>
    string? ExtractXml(Stream pdfStream);
}
