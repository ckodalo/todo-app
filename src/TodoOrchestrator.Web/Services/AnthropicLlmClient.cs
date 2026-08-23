using System.Net.Http.Json;
using System.Text.Json.Nodes;
using TodoOrchestrator.Web.Models;

namespace TodoOrchestrator.Web.Services;

public class AnthropicLlmClient(HttpClient http)
{
    public async Task<string> GetCompletionAsync(LlmSettings settings, string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            throw new InvalidOperationException("No Anthropic API key configured. Set it on the Settings page.");
        }

        var baseUrl = string.IsNullOrWhiteSpace(settings.BaseUrl) ? "https://api.anthropic.com" : settings.BaseUrl.TrimEnd('/');
        var model = string.IsNullOrWhiteSpace(settings.Model) ? "claude-sonnet-5" : settings.Model;

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/v1/messages");
        request.Headers.Add("x-api-key", settings.ApiKey);
        request.Headers.Add("anthropic-version", "2023-06-01");
        request.Content = JsonContent.Create(new
        {
            model,
            max_tokens = 1024,
            system = systemPrompt,
            messages = new[] { new { role = "user", content = userPrompt } }
        });

        using var response = await http.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Anthropic API error ({(int)response.StatusCode}): {body}");
        }

        var json = JsonNode.Parse(body);
        var text = json?["content"]?[0]?["text"]?.GetValue<string>();
        return text ?? "(no response)";
    }
}
