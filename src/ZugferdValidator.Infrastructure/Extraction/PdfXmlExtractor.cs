using System.Text;
using iText.Kernel.Pdf;
using Microsoft.Extensions.Logging;
using ZugferdValidator.Domain.Interfaces;

namespace ZugferdValidator.Infrastructure.Extraction;

/// <summary>
/// Extracts the embedded factur-x.xml / ZUGFeRD-invoice.xml from a PDF/A-3 container
/// using iText7.
/// </summary>
public class PdfXmlExtractor : IXmlExtractor
{
    private readonly ILogger<PdfXmlExtractor> _logger;

    /// <summary>
    /// Known file names for the embedded ZUGFeRD/Factur-X XML.
    /// </summary>
    private static readonly string[] KnownXmlFileNames =
    {
        "factur-x.xml",
        "zugferd-invoice.xml",
        "ZUGFeRD-invoice.xml",
        "xrechnung.xml"
    };

    public PdfXmlExtractor(ILogger<PdfXmlExtractor> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public string? ExtractXml(Stream pdfStream)
    {
        try
        {
            using var reader = new PdfReader(pdfStream);
            using var document = new PdfDocument(reader);

            _logger.LogInformation("Searching for embedded XML in PDF ({Pages} pages)", document.GetNumberOfPages());

            // Get the Names dictionary from the catalog
            var catalog = document.GetCatalog().GetPdfObject();
            var names = catalog.GetAsDictionary(PdfName.Names);
            if (names == null)
            {
                _logger.LogWarning("PDF has no Names dictionary — no embedded files");
                return null;
            }

            var embeddedFiles = names.GetAsDictionary(PdfName.EmbeddedFiles);
            if (embeddedFiles == null)
            {
                _logger.LogWarning("PDF has no EmbeddedFiles dictionary");
                return null;
            }

            // Get the name tree of embedded files
            var namesArray = embeddedFiles.GetAsArray(PdfName.Names);
            if (namesArray == null || namesArray.Size() == 0)
            {
                _logger.LogWarning("EmbeddedFiles Names array is empty");
                return null;
            }

            // Iterate through name/value pairs in the array
            for (int i = 0; i < namesArray.Size() - 1; i += 2)
            {
                var name = namesArray.GetAsString(i)?.GetValue() ?? "";
                var fileSpec = namesArray.GetAsDictionary(i + 1);

                _logger.LogDebug("Found embedded file: {Name}", name);

                // Check if this is one of the known ZUGFeRD XML file names
                if (IsZugferdXml(name) && fileSpec != null)
                {
                    var xml = ExtractFromFileSpec(fileSpec, name);
                    if (xml != null)
                    {
                        _logger.LogInformation("Successfully extracted ZUGFeRD XML ({Name}, {Length} chars)", name, xml.Length);
                        return xml;
                    }
                }
            }

            _logger.LogWarning("No ZUGFeRD/Factur-X XML found in embedded files. Known names: {Names}",
                string.Join(", ", KnownXmlFileNames));
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to extract XML from PDF");
            throw;
        }
    }

    private static bool IsZugferdXml(string fileName)
    {
        return KnownXmlFileNames.Any(known =>
            fileName.Equals(known, StringComparison.OrdinalIgnoreCase));
    }

    private string? ExtractFromFileSpec(PdfDictionary fileSpec, string name)
    {
        var ef = fileSpec.GetAsDictionary(PdfName.EF);
        if (ef == null) return null;

        var stream = ef.GetAsStream(PdfName.F);
        if (stream == null) return null;

        var bytes = stream.GetBytes();
        var xml = Encoding.UTF8.GetString(bytes);

        _logger.LogDebug("Extracted {Bytes} bytes from {Name}", bytes.Length, name);
        return xml;
    }
}
