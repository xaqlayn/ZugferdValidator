# ZUGFeRD Invoice Validator

Validate ZUGFeRD/Factur-X electronic invoices against **EN 16931** standards with a Blazor web dashboard showing pass/fail results per invoice and per line item.

## 🏗️ Architecture

```
PDF Invoice  →  Extract XML  →  XSD Validate  →  Parse CII  →  Business Rules  →  Results
                 (iText7)       (System.Xml)     (LINQ to XML)   (7 rules)        (Dashboard)
```

### Three Validation Layers

| Layer | What it checks | Implementation |
|-------|---------------|----------------|
| **XML Extraction** | Is there a `factur-x.xml` embedded in the PDF? | iText7 PDF attachment reader |
| **XSD Schema** | Is the XML structurally valid CII? | `System.Xml.Schema.XmlSchemaSet` |
| **Business Rules** | Do the values make sense legally? | 7 custom `IValidationRule` implementations |

### Business Rules (7)

| Rule | ID | What it checks |
|------|----|----------------|
| Mandatory Fields | BR-01..07 | Invoice number, date, currency, seller/buyer names |
| Total Amounts | BR-CO-10/13 | LineTotalAmount + TaxTotalAmount = GrandTotalAmount |
| IBAN Format | BR-DE-19 | ISO 13616 country code, length, MOD 97-10 check digits |
| VAT Number | BR-DE-VAT | Country-specific format (DE, AT, FR, IT, ES, NL, etc.) |
| Tax Calculation | BR-CO-14 | Quantity × UnitPrice ≈ NetAmount per line item |
| Date Consistency | BR-CO-25 | Issue date ≤ Due date, not far future |
| Currency Code | BR-CL-04 | Valid ISO 4217 (EUR, USD, CHF, etc.) |

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- (Optional) ZUGFeRD XSD files from [ferd-net.de](https://www.ferd-net.de/) for schema validation

## 🚀 Quick Start

```bash
cd ZugferdValidator
dotnet build
dotnet run --project src/ZugferdValidator.Web
```

Open **https://localhost:5001** in your browser.

## 🎮 Usage

1. Navigate to **Validate** in the sidebar
2. **Upload** one or more ZUGFeRD PDF invoices (or raw CII XML files)
3. See instant **green ✅ / red ❌** results for each invoice
4. Click an invoice to drill into **line-item-level details** with exact error highlights

## 📁 Project Structure

```
ZugferdValidator/
├── src/
│   ├── ZugferdValidator.Domain/           # Models, interfaces, rule contracts
│   ├── ZugferdValidator.Infrastructure/   # iText7 extraction, CII parser, validators
│   │   └── Validation/Rules/             # 7 business rule implementations
│   └── ZugferdValidator.Web/             # Blazor Server + MudBlazor dashboard
│       └── Components/
│           ├── Pages/                    # Home (dashboard), Validate (upload)
│           └── Shared/                   # StatusCard, IssueList, LineItemGrid
├── tests/
│   └── ZugferdValidator.Tests/           # 30+ test cases with sample XML
└── ZugferdValidator.sln
```

## 🧪 Running Tests

```bash
dotnet test --verbosity normal
```

## 🔧 Adding XSD Schemas

For full XSD validation, download the official schemas from [FeRD](https://www.ferd-net.de/):

1. Download the ZUGFeRD 2.3 release package
2. Copy the `.xsd` files into `src/ZugferdValidator.Infrastructure/Schemas/`
3. They will be automatically embedded as resources at build time

Without XSD files, the tool will skip schema validation (with a warning) and still run all business rules.

## License

Private / Internal Use
