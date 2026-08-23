using Microsoft.EntityFrameworkCore;
using TodoOrchestrator.Web.Data;
using TodoOrchestrator.Web.Models;

namespace TodoOrchestrator.Web.Services;

public class LlmClient(IDbContextFactory<AppDbContext> dbFactory, AnthropicLlmClient anthropic, OpenAiLlmClient openAi) : ILlmClient
{
    public async Task<string> GetCompletionAsync(string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var settings = await db.LlmSettings.AsNoTracking().FirstOrDefaultAsync(ct) ?? new LlmSettings();

        return settings.Provider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase)
            ? await openAi.GetCompletionAsync(settings, systemPrompt, userPrompt, ct)
            : await anthropic.GetCompletionAsync(settings, systemPrompt, userPrompt, ct);
    }
}
