using System.ComponentModel.DataAnnotations;

namespace TodoOrchestrator.Web.Models;

public class TodoCategory
{
    public int Id { get; set; }

    [Required, MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string ColorHex { get; set; } = "#6c757d";

    public DateTimeOffset CreatedAt { get; set; }

    public List<TodoItem> Items { get; set; } = [];
}
