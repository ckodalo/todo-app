using System.ComponentModel.DataAnnotations;

namespace TodoOrchestrator.Web.Models;

public class LinkedInSettings
{
    public int Id { get; set; }

    [MaxLength(200)]
    public string ClientId { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ClientSecret { get; set; } = string.Empty;

    [MaxLength(300)]
    public string RedirectUri { get; set; } = "https://localhost:7151/signin/linkedin/callback";

    [MaxLength(4000)]
    public string? AccessToken { get; set; }

    public DateTimeOffset? AccessTokenExpiresAt { get; set; }

    [MaxLength(200)]
    public string? PersonUrn { get; set; }

    [MaxLength(200)]
    public string? DisplayName { get; set; }
}
