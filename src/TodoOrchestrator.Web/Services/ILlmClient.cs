namespace TodoOrchestrator.Web.Services;

public interface ILlmClient
{
    Task<string> GetCompletionAsync(string systemPrompt, string userPrompt, CancellationToken ct = default);
}
