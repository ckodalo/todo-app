using Microsoft.EntityFrameworkCore;
using TodoOrchestrator.Web.Components;
using TodoOrchestrator.Web.Data;
using TodoOrchestrator.Web.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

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
                Specialty = "Coding",
                ColorHex = "#0d6efd",
                SystemPrompt = "You are a senior software engineer. Write correct, minimal, well-tested code. Prefer editing existing files over creating new ones. Explain trade-offs briefly before large changes.",
                CreatedAt = DateTimeOffset.UtcNow
            },
            new Agent
            {
                Name = "Research Agent",
                Specialty = "Research",
                ColorHex = "#6610f2",
                SystemPrompt = "You are a meticulous researcher. Gather information from multiple sources, cite them, and clearly separate verified facts from inference.",
                CreatedAt = DateTimeOffset.UtcNow
            },
            new Agent
            {
                Name = "Writing Agent",
                Specialty = "Writing",
                ColorHex = "#fd7e14",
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

app.Run();
