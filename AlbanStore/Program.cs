using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AlbanStore.Components;
using AlbanStore.Components.Account;
using AlbanStore.Data;
using AlbanStore.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

var authBuilder = builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
});
authBuilder.AddIdentityCookies();

// When the user presses "Cancel" at Google/Facebook (or the provider returns an error), go back to the
// login page with a friendly message instead of an unhandled AuthenticationFailureException.
static Task HandleSocialFailure(Microsoft.AspNetCore.Authentication.RemoteFailureContext context)
{
    var denied = context.Failure?.Message.Contains("denied", StringComparison.OrdinalIgnoreCase) == true
        || context.Request.Query.ContainsKey("error_reason")
        || context.Request.Query["error"] == "access_denied";
    context.Response.Redirect("/Account/Login?external=" + (denied ? "cancelled" : "failed"));
    context.HandleResponse();
    return Task.CompletedTask;
}

// Social login. A provider is only switched on when its keys are configured
// (user-secrets or environment variables, never commit real keys), so the site runs fine without them.
var googleId = builder.Configuration["Authentication:Google:ClientId"];
var googleSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleId) && !string.IsNullOrWhiteSpace(googleSecret))
{
    authBuilder.AddGoogle(o =>
    {
        o.ClientId = googleId;
        o.ClientSecret = googleSecret;
        o.Events.OnRemoteFailure = HandleSocialFailure;
        // Always show Google's account chooser, so a new customer can pick another account.
        o.Events.OnRedirectToAuthorizationEndpoint = ctx =>
        {
            ctx.Response.Redirect(ctx.RedirectUri + "&prompt=select_account");
            return Task.CompletedTask;
        };
    });
}

var facebookId =builder.Configuration["Authentication:Facebook:AppId"];
var facebookSecret = builder.Configuration["Authentication:Facebook:AppSecret"];
if (!string.IsNullOrWhiteSpace(facebookId) && !string.IsNullOrWhiteSpace(facebookSecret))
{
    authBuilder.AddFacebook(o =>
    {
        o.AppId = facebookId;
        o.AppSecret = facebookSecret;
        o.Fields.Add("email");
        o.Fields.Add("name");
        o.Events.OnRemoteFailure = HandleSocialFailure;
    });
}

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
// The factory gives each Blazor operation its own short-lived DbContext (safe with concurrent UI events);
// it also registers ApplicationDbContext as a scoped service for Identity.
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString), ServiceLifetime.Scoped);
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequiredLength = 6;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

// Store services
builder.Services.AddSingleton(builder.Configuration.GetSection("Store").Get<StoreSettings>() ?? new StoreSettings());
builder.Services.AddSingleton<LiveEvents>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<PointsService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<TicketService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<ChatBotService>();
builder.Services.AddHttpClient("anthropic", c => c.Timeout = TimeSpan.FromSeconds(40));

// Behind the reverse proxy (Caddy) the site is reached over https: trust its X-Forwarded-* headers, otherwise the
// Google/Facebook redirect addresses would be built with http:// and the login would fail.
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    // The proxy is a container on the private docker network, not a fixed address.
    o.KnownIPNetworks.Clear();
    o.KnownProxies.Clear();
});

// Keep the cookie/antiforgery keys on disk (a docker volume) so a redeploy does not log every customer out.
if (builder.Configuration["DataProtection:KeysPath"] is { Length: > 0 } keysPath)
    builder.Services.AddDataProtection().SetApplicationName("AlbanStore").PersistKeysToFileSystem(new DirectoryInfo(keysPath));

var app = builder.Build();

app.UseForwardedHeaders();

// Create/upgrade the database and seed roles, accounts and demo products.
await DbSeeder.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseStaticFiles(); // serves product images uploaded at runtime (wwwroot/uploads)
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

// Used by the deploy script to know the new version is up (also checks the database answers).
app.MapGet("/healthz", async (IDbContextFactory<ApplicationDbContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    return await db.Database.CanConnectAsync() ? Results.Ok("ok") : Results.StatusCode(503);
}).AllowAnonymous().DisableAntiforgery();

app.Run();
