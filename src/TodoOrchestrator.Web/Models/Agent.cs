using System.ComponentModel.DataAnnotations;

namespace TodoOrchestrator.Web.Models;

public class Agent
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string SystemPrompt { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

    public List<TodoItem> AssignedItems { get; set; } = [];
}
