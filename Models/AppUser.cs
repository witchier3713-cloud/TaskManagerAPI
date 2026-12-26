namespace TaskManagerApi.Models;
public class AppUser { public int Id {get;set;} public string UserName {get;set;}=string.Empty; public string Email {get;set;}=string.Empty; public string PasswordHash {get;set;}=string.Empty; public DateTime CreatedAtUtc {get;set;}=DateTime.UtcNow; public List<TaskItem> Tasks {get;set;}=[]; }
