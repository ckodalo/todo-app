using System.ComponentModel.DataAnnotations;

namespace TodoOrchestrator.Web.Models;

public class LlmSettings
{
    public int Id { get; set; }

    [MaxLength(20)]
    public string Provider { get; set; } = "Anthropic";

    [MaxLength(200)]
    public string ApiKey { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Model { get; set; } = string.Empty;

    [MaxLength(200)]
    public string BaseUrl { get; set; } = string.Empty;
}
