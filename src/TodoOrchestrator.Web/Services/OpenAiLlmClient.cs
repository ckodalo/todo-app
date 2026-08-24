using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using TodoOrchestrator.Web.Models;

namespace TodoOrchestrator.Web.Services;

public class OpenAiLlmClient(HttpClient http)
{
    public async Task<string> GetCompletionAsync(LlmSettings settings, string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            throw new InvalidOperationException("No API key configured. Set it on the Settings page.");
        }

        var baseUrl = string.IsNullOrWhiteSpace(settings.BaseUrl) ? "https://api.openai.com" : settings.BaseUrl.TrimEnd('/');
        var isQwenEndpoint = baseUrl.Contains("dashscope", StringComparison.OrdinalIgnoreCase)
            || baseUrl.Contains("maas.aliyuncs.com", StringComparison.OrdinalIgnoreCase);
        var configuredModel = settings.Model.Trim();
        var model = string.IsNullOrWhiteSpace(configuredModel)
            ? isQwenEndpoint ? "qwen3.7-plus" : "gpt-4o-mini"
            : isQwenEndpoint && configuredModel.Equals("qwen-plus", StringComparison.OrdinalIgnoreCase)
                ? "qwen3.7-plus"
                : configuredModel;

        var completionsUrl = baseUrl.EndsWith("/v1", StringComparison.OrdinalIgnoreCase)
            ? $"{baseUrl}/chat/completions"
            : $"{baseUrl}/v1/chat/completions";

        using var request = new HttpRequestMessage(HttpMethod.Post, completionsUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey);
        request.Content = JsonContent.Create(new
        {
            model,
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            }
        });

        using var response = await http.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"OpenAI-compatible API error ({(int)response.StatusCode}): {body}");
        }

        var json = JsonNode.Parse(body);
        var text = json?["choices"]?[0]?["message"]?["content"]?.GetValue<string>();
        return text ?? "(no response)";
    }
}
