using System.ComponentModel.DataAnnotations;

namespace TodoOrchestrator.Web.Models;

public class TodoItem
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public int CategoryId { get; set; }
    public TodoCategory? Category { get; set; }

    public int? AssignedAgentId { get; set; }
    public Agent? AssignedAgent { get; set; }

    public TodoStatus Status { get; set; } = TodoStatus.Todo;

    [MaxLength(60)]
    public string CreatedBy { get; set; } = "me";

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    public string? AgentOutput { get; set; }
    public DateTimeOffset? AgentOutputAt { get; set; }

    public DateTimeOffset? LinkedInPostedAt { get; set; }
}
