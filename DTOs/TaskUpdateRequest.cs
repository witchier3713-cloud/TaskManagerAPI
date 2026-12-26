using System.ComponentModel.DataAnnotations;
using TaskManagerApi.Models;
namespace TaskManagerApi.DTOs;
public class TaskUpdateRequest { [Required,MinLength(1),MaxLength(120)] public string Title {get;set;}=string.Empty; [MaxLength(2000)] public string? Description {get;set;} public TaskStatus Status {get;set;} public TaskPriority Priority {get;set;} public DateTime? DueDateUtc {get;set;} }
