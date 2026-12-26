using TaskManagerApi.Models;
namespace TaskManagerApi.DTOs;
public record TaskResponse(int Id,string Title,string? Description,TaskStatus Status,TaskPriority Priority,DateTime? DueDateUtc,DateTime CreatedAtUtc,DateTime? UpdatedAtUtc);
