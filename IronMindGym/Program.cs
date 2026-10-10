using System.Globalization;
using System.Net;
using IronMindGym.Api;
using IronMindGym.Data;
using IronMindGym.Hosting;
using IronMindGym.Seed;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;

if (args is [HealthProbe.Argument])
    return await HealthProbe.Run();

var builder = WebApplication.CreateBuilder(args);

var keyDirectory = builder.Configuration["DataProtection:KeyDirectory"];
if (!string.IsNullOrWhiteSpace(keyDirectory))
    builder.Services.AddDataProtection().PersistKeysToFileSystem(Directory.CreateDirectory(keyDirectory));
var proxySetting = builder.Configuration["ReverseProxy:KnownProxy"];
IPAddress? knownProxy = null;
if (!string.IsNullOrWhiteSpace(proxySetting) && !IPAddress.TryParse(proxySetting, out knownProxy))
    throw new InvalidOperationException("ReverseProxy:KnownProxy must be the IP address of the proxy.");
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    if (knownProxy is not null)
        options.KnownProxies.Add(knownProxy);
});
builder.Services.AddIronMindServices(builder.Configuration);
builder.Services.AddSessionSecurity(builder.Environment);

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IronMindDbContext>();
    await DatabaseMigrations.ApplyAsync(db, app.Lifetime.ApplicationStopping);
    var demoData = app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("Seed:DemoData");
    await DataSeeder.SeedAsync(db, demoData, app.Services.GetRequiredService<TimeProvider>(), app.Lifetime.ApplicationStopping);
}

app.UseForwardedHeaders();
app.UseSecurityHeaders();
// Before the exception handler, which words a refusal in the language of the request.
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-US", "en"),
    SupportedCultures = [new CultureInfo("en-US")],
    SupportedUICultures = [new CultureInfo("en"), new CultureInfo("uk")],
    RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()]
});
app.UseExceptionHandler();
if (!app.Environment.IsDevelopment())
    app.UseHsts();

// Hashed bundles never change; the other files are revalidated on every visit.
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = file => file.Context.Response.Headers.CacheControl =
        file.Context.Request.Path.StartsWithSegments("/assets") ? "public, max-age=31536000, immutable" : "no-cache"
});
app.UseRouting();
app.UseRateLimiter();
app.UseCookiePolicy();
app.UseAuthentication();
app.UseAuthorization();
app.UseCsrfProtection();
app.MapApi();
app.MapPages();
app.MapHealthChecks(HealthProbe.Path).AllowAnonymous();
// The description of the API is for its developers: /openapi/v1.json.
if (app.Environment.IsDevelopment())
    app.MapOpenApi().AllowAnonymous();
await app.RunAsync();
return 0;
