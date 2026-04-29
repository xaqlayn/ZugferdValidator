using Microsoft.Extensions.DependencyInjection;
using ZugferdValidator.Domain.Interfaces;
using ZugferdValidator.Domain.Rules;
using ZugferdValidator.Infrastructure.Extraction;
using ZugferdValidator.Infrastructure.Parsing;
using ZugferdValidator.Infrastructure.Validation;
using ZugferdValidator.Infrastructure.Validation.Rules;

namespace ZugferdValidator.Infrastructure;

/// <summary>
/// Registers all infrastructure services into DI.
/// </summary>
public static class ServiceRegistration
{
    public static IServiceCollection AddZugferdValidatorInfrastructure(this IServiceCollection services)
    {
        // Extraction
        services.AddSingleton<IXmlExtractor, PdfXmlExtractor>();

        // Parsing
        services.AddSingleton<IInvoiceParser, CiiInvoiceParser>();

        // Schema validation
        services.AddSingleton<ISchemaValidator, XsdSchemaValidator>();

        // Business rules (all registered as IValidationRule)
        services.AddSingleton<IValidationRule, MandatoryFieldsRule>();
        services.AddSingleton<IValidationRule, TotalAmountRule>();
        services.AddSingleton<IValidationRule, IbanFormatRule>();
        services.AddSingleton<IValidationRule, VatNumberRule>();
        services.AddSingleton<IValidationRule, TaxCalculationRule>();
        services.AddSingleton<IValidationRule, DateConsistencyRule>();
        services.AddSingleton<IValidationRule, CurrencyCodeRule>();

        // Business rule engine
        services.AddSingleton<IBusinessRuleValidator, BusinessRuleEngine>();

        return services;
    }
}
