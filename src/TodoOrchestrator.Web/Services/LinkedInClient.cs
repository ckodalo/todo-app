using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using TodoOrchestrator.Web.Data;

namespace TodoOrchestrator.Web.Services;

public class LinkedInClient(HttpClient http, IDbContextFactory<AppDbContext> dbFactory)
{
    public async Task PostAsync(string text, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var settings = await db.LinkedInSettings.AsNoTracking().FirstOrDefaultAsync(ct);

        if (settings is null || string.IsNullOrWhiteSpace(settings.AccessToken) || string.IsNullOrWhiteSpace(settings.PersonUrn))
        {
            throw new InvalidOperationException("LinkedIn is not connected. Go to Settings and connect your LinkedIn account.");
        }

        if (settings.AccessTokenExpiresAt is not null && settings.AccessTokenExpiresAt <= DateTimeOffset.UtcNow)
        {
            throw new InvalidOperationException("Your LinkedIn connection has expired. Reconnect on the Settings page.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.linkedin.com/v2/ugcPosts");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.AccessToken);
        request.Headers.Add("X-Restli-Protocol-Version", "2.0.0");
        request.Content = JsonContent.Create(new
        {
            author = settings.PersonUrn,
            lifecycleState = "PUBLISHED",
            specificContent = new Dictionary<string, object>
            {
                ["com.linkedin.ugc.ShareContent"] = new
                {
                    shareCommentary = new { text },
                    shareMediaCategory = "NONE"
                }
            },
            visibility = new Dictionary<string, string>
            {
                ["com.linkedin.ugc.MemberNetworkVisibility"] = "PUBLIC"
            }
        });

        using var response = await http.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"LinkedIn API error ({(int)response.StatusCode}): {body}");
        }
    }
}
