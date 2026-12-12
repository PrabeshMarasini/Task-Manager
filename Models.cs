namespace TaskManager;

public enum TaskState { ToDo, InProgress, Done, Overdue }

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime? Deadline { get; set; }
    public TaskState Status { get; set; }
    public int Progress { get; set; }
    public int CreatorId { get; set; }
    public User? Creator { get; set; }
    public int AssigneeId { get; set; }
    public User? Assignee { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
