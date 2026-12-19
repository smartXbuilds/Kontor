using MudBlazor.Services;
using Kontor.Components;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;
using MudBlazor.Extensions;
using Kontor.Services;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Globalization;

var supportedCultures = new[]
{
    new CultureInfo("en-US"),
    new CultureInfo("de-DE"),
    new CultureInfo("es-ES"),
    new CultureInfo("fr-FR"),
    new CultureInfo("zh-CN"),
    new CultureInfo("ja-JP"),
};

var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
builder.Services.AddMudServices();

// MudBlazor.Extensions: provides the office editors (document, spreadsheet, slides, notebook)
// It also registers the MudBlazor.Markdown services (AddMudMarkdownServices) used by the markdown editor.
builder.Services.AddMudExtensions();

// CodeBeam.MudBlazor.Extensions: MudSplitter (side-by-side view), MudJsonTreeView (JSON preview).
// Called by its full name: both libraries name their registration method AddMudExtensions.
MudExtensions.Services.ExtensionServiceCollectionExtensions.AddMudExtensions(builder.Services);

// File storage for the office documents (plain files in a folder, see Kontor:DocumentsPath)
builder.Services.Configure<KontorOptions>(builder.Configuration.GetSection(KontorOptions.SectionName));
builder.Services.AddSingleton<DocumentStore>();
builder.Services.AddSingleton<PdfExporter>();

// Localization: RESX-backed UI strings (see Resources/Locals.resx), switched via
// the Culture/Set cookie endpoint below — no client-side i18n JS.
builder.Services.AddLocalization();
// The office editors of MudBlazor.Extensions look up their (English) texts through IStringLocalizer<T>;
// this replaces the RESX-based default with the translation tables in Resources/EditorTexts.
builder.Services.AddSingleton(typeof(IStringLocalizer<>), typeof(EditorStringLocalizer<>));
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

// OpenTelemetry: traces + metrics + logs, exported via OTLP for local evaluation
// (e.g. with the .NET Aspire Dashboard, see README.md). Endpoint is read from the
// standard OTEL_EXPORTER_OTLP_ENDPOINT env var / OpenTelemetry:OtlpEndpoint config key,
// defaulting to http://localhost:4317 (OTLP/gRPC) when unset.
var otlpEndpoint = builder.Configuration["OpenTelemetry:OtlpEndpoint"];
builder.Logging.AddOpenTelemetry(options =>
{
    options.IncludeFormattedMessage = true;
    options.IncludeScopes = true;
});
var otelBuilder = builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(builder.Environment.ApplicationName))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation())
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation());

if (Uri.TryCreate(otlpEndpoint, UriKind.Absolute, out var otlpUri))
{
    otelBuilder.UseOtlpExporter(OtlpExportProtocol.Grpc, otlpUri);
}
else
{
    otelBuilder.UseOtlpExporter();
}

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("de-DE"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures,
    // Only the culture cookie (set by CultureSelector) counts; the browser's Accept-Language is
    // ignored so the app stays German unless switched explicitly.
    RequestCultureProviders = [new CookieRequestCultureProvider()]
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseHttpsRedirection();


// Required by MudBlazor.Extensions on Blazor Server: hands the IJSRuntime to its JS import helper.
// Note: it is stored in a static field, which is fine for a single-user app.
app.Use(MudExWebApp.MudExMiddleware);

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Read-only access to the documents folder, used by the PDF viewer (and later for downloads).
// No authentication: like the rest of the app, only run it on a trusted network.
app.MapGet("files/{name}", (string name, DocumentStore store) =>
    DocumentStore.IsValidName(name) && store.Exists(name)
        ? Results.File(store.OpenRead(name), DocumentKinds.ContentType(name), enableRangeProcessing: true)
        : Results.NotFound());

// Workaround: Gotho.BlazorPdf sets pdf.js' workerSrc to "./pdf.worker-<version>.min.mjs". Loaded via
// MudBlazor.Extensions this resolves against the page, not _content/Gotho.BlazorPdf/, so pdf.js falls back
// to slow main-thread parsing. Redirect it to the real file.
app.MapGet("pdf.worker-{version}.min.mjs", (string version) =>
    Results.Redirect($"/_content/Gotho.BlazorPdf/pdf.worker-{version}.min.mjs"));

// Sets the ASP.NET Core culture cookie and redirects back; UseRequestLocalization
// picks it up on the next request. Called by CultureSelector.razor.
app.MapGet("Culture/Set", (HttpRequest request, string culture, string redirectUri) =>
{
    request.HttpContext.Response.Cookies.Append(
        CookieRequestCultureProvider.DefaultCookieName,
        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture, culture)),
        new CookieOptions
        {
            IsEssential = true,
            Path = "/",
            Expires = DateTimeOffset.UtcNow.AddYears(1)
        });

    return Results.LocalRedirect(redirectUri);
});

app.Run();
