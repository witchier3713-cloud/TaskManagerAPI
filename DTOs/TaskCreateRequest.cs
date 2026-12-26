using System.ComponentModel.DataAnnotations;
using TaskManagerApi.Models;
namespace TaskManagerApi.DTOs;
public class TaskCreateRequest { [Required,MinLength(1),MaxLength(120)] public string Title {get;set;}=string.Empty; [MaxLength(2000)] public string? Description {get;set;} public TaskStatus Status {get;set;}=TaskStatus.Todo; public TaskPriority Priority {get;set;}=TaskPriority.Medium; public DateTime? DueDateUtc {get;set;} }
