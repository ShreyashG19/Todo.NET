namespace backend.Models;

public class Todo
{
    public string TodoId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string TodoContent { get; set; } = string.Empty;

    public bool Completed { get; set; } = false;
}