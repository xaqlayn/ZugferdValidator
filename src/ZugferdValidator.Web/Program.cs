using MudBlazor.Services;
using ZugferdValidator.Infrastructure;
using ZugferdValidator.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
builder.Services.AddMudServices();

// Add Blazor services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add ZugferdValidator infrastructure
builder.Services.AddZugferdValidatorInfrastructure();

// Add the validation orchestrator as scoped (per-session state)
builder.Services.AddScoped<InvoiceValidationService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<ZugferdValidator.Web.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
