using System.Net.Http.Headers;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using TodoOrchestrator.Web.Components;
using TodoOrchestrator.Web.Data;
using TodoOrchestrator.Web.Models;
using TodoOrchestrator.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<CategoryFilterState>();

builder.Services.AddHttpClient<AnthropicLlmClient>();
builder.Services.AddHttpClient<OpenAiLlmClient>();
builder.Services.AddScoped<ILlmClient, LlmClient>();
builder.Services.AddHttpClient<LinkedInClient>();
builder.Services.AddHttpClient("linkedin-oauth");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Categories.Any())
    {
        db.Categories.AddRange(
            new TodoCategory { Name = "Coding", ColorHex = "#0d6efd", CreatedAt = DateTimeOffset.UtcNow },
            new TodoCategory { Name = "General", ColorHex = "#6c757d", CreatedAt = DateTimeOffset.UtcNow }
        );
        db.SaveChanges();
    }

    if (!db.Agents.Any())
    {
        db.Agents.AddRange(
            new Agent
            {
                Name = "Coding Agent",
                SystemPrompt = "You are a senior software engineer. Write correct, minimal, well-tested code. Prefer editing existing files over creating new ones. Explain trade-offs briefly before large changes.",
                CreatedAt = DateTimeOffset.UtcNow
            },
            new Agent
            {
                Name = "Research Agent",
                SystemPrompt = "You are a meticulous researcher. Gather information from multiple sources, cite them, and clearly separate verified facts from inference.",
                CreatedAt = DateTimeOffset.UtcNow
            },
            new Agent
            {
                Name = "Writing Agent",
                SystemPrompt = "You are a clear, concise technical writer. Favor plain language, short sentences, and concrete examples over jargon.",
                CreatedAt = DateTimeOffset.UtcNow
            }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapGet("/signin/linkedin/start", async (HttpContext ctx, IDbContextFactory<AppDbContext> dbFactory) =>
{
    await using var db = await dbFactory.CreateDbContextAsync();
    var settings = await db.LinkedInSettings.AsNoTracking().FirstOrDefaultAsync();
    if (settings is null || string.IsNullOrWhiteSpace(settings.ClientId) || string.IsNullOrWhiteSpace(settings.RedirectUri))
    {
        return Results.Redirect("/settings?linkedin_error=not_configured");
    }

    var state = Guid.NewGuid().ToString("N");
    ctx.Response.Cookies.Append("li_oauth_state", state, new CookieOptions
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Lax,
        MaxAge = TimeSpan.FromMinutes(10)
    });

    var scope = Uri.EscapeDataString("openid profile w_member_social");
    var redirectUri = Uri.EscapeDataString(settings.RedirectUri);
    var clientId = Uri.EscapeDataString(settings.ClientId);
    var authUrl = $"https://www.linkedin.com/oauth/v2/authorization?response_type=code&client_id={clientId}&redirect_uri={redirectUri}&state={state}&scope={scope}";

    return Results.Redirect(authUrl);
});

app.MapGet("/signin/linkedin/callback", async (
    HttpContext ctx,
    IDbContextFactory<AppDbContext> dbFactory,
    IHttpClientFactory httpClientFactory,
    string? code,
    string? state,
    string? error) =>
{
    if (!string.IsNullOrEmpty(error))
    {
        return Results.Redirect("/settings?linkedin_error=denied");
    }

    var cookieState = ctx.Request.Cookies["li_oauth_state"];
    ctx.Response.Cookies.Delete("li_oauth_state");
    if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(state) || state != cookieState)
    {
        return Results.Redirect("/settings?linkedin_error=state_mismatch");
    }

    await using var db = await dbFactory.CreateDbContextAsync();
    var settings = await db.LinkedInSettings.FirstOrDefaultAsync();
    if (settings is null || string.IsNullOrWhiteSpace(settings.ClientId) || string.IsNullOrWhiteSpace(settings.ClientSecret))
    {
        return Results.Redirect("/settings?linkedin_error=not_configured");
    }

    var http = httpClientFactory.CreateClient("linkedin-oauth");

    var tokenResponse = await http.PostAsync("https://www.linkedin.com/oauth/v2/accessToken",
        new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "authorization_code",
            ["code"] = code,
            ["redirect_uri"] = settings.RedirectUri,
            ["client_id"] = settings.ClientId,
            ["client_secret"] = settings.ClientSecret
        }));

    var tokenBody = await tokenResponse.Content.ReadAsStringAsync();
    if (!tokenResponse.IsSuccessStatusCode)
    {
        return Results.Redirect("/settings?linkedin_error=token_exchange_failed");
    }

    var tokenJson = JsonNode.Parse(tokenBody);
    var accessToken = tokenJson?["access_token"]?.GetValue<string>();
    var expiresIn = tokenJson?["expires_in"]?.GetValue<int>() ?? 0;

    if (string.IsNullOrEmpty(accessToken))
    {
        return Results.Redirect("/settings?linkedin_error=token_exchange_failed");
    }

    using var userInfoRequest = new HttpRequestMessage(HttpMethod.Get, "https://api.linkedin.com/v2/userinfo");
    userInfoRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    var userInfoResponse = await http.SendAsync(userInfoRequest);
    var userInfoBody = await userInfoResponse.Content.ReadAsStringAsync();
    var userInfoJson = userInfoResponse.IsSuccessStatusCode ? JsonNode.Parse(userInfoBody) : null;
    var sub = userInfoJson?["sub"]?.GetValue<string>();
    var name = userInfoJson?["name"]?.GetValue<string>();

    settings.AccessToken = accessToken;
    settings.AccessTokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(expiresIn);
    settings.PersonUrn = sub is not null ? $"urn:li:person:{sub}" : null;
    settings.DisplayName = name;
    await db.SaveChangesAsync();

    return Results.Redirect("/settings?linkedin_connected=1");
});

app.Run();
