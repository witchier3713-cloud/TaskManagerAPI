namespace TaskManagerApi.Models;
public enum TaskStatus { Todo, InProgress, Completed }
public enum TaskPriority { Low, Medium, High }
public class TaskItem { public int Id {get;set;} public string Title {get;set;}=string.Empty; public string? Description {get;set;} public TaskStatus Status {get;set;}=TaskStatus.Todo; public TaskPriority Priority {get;set;}=TaskPriority.Medium; public DateTime? DueDateUtc {get;set;} public DateTime CreatedAtUtc {get;set;}=DateTime.UtcNow; public DateTime? UpdatedAtUtc {get;set;} public int OwnerId {get;set;} public AppUser? Owner {get;set;} }
