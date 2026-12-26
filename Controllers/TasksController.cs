using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;
namespace TaskManagerApi.Controllers;
[ApiController][Authorize][Route("api/[controller]")]
public class TasksController(AppDbContext db):ControllerBase
{
 int UserId=>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
 [HttpGet] public async Task<ActionResult<IEnumerable<TaskResponse>>> GetAll([FromQuery]TaskStatus? status,[FromQuery]TaskPriority? priority,[FromQuery]string? search)
 {
  var q=db.Tasks.Where(t=>t.OwnerId==UserId); if(status.HasValue)q=q.Where(t=>t.Status==status.Value); if(priority.HasValue)q=q.Where(t=>t.Priority==priority.Value);
  if(!string.IsNullOrWhiteSpace(search))q=q.Where(t=>t.Title.Contains(search)||(t.Description!=null&&t.Description.Contains(search)));
  return Ok((await q.OrderByDescending(t=>t.CreatedAtUtc).ToListAsync()).Select(ToResponse));
 }
 [HttpGet("{id:int}")] public async Task<ActionResult<TaskResponse>> GetById(int id){var t=await db.Tasks.FirstOrDefaultAsync(x=>x.Id==id&&x.OwnerId==UserId);return t is null?NotFound():Ok(ToResponse(t));}
 [HttpPost] public async Task<ActionResult<TaskResponse>> Create(TaskCreateRequest r){var t=new TaskItem{Title=r.Title.Trim(),Description=r.Description,Status=r.Status,Priority=r.Priority,DueDateUtc=r.DueDateUtc,OwnerId=UserId};db.Tasks.Add(t);await db.SaveChangesAsync();return CreatedAtAction(nameof(GetById),new{id=t.Id},ToResponse(t));}
 [HttpPut("{id:int}")] public async Task<ActionResult<TaskResponse>> Update(int id,TaskUpdateRequest r){var t=await db.Tasks.FirstOrDefaultAsync(x=>x.Id==id&&x.OwnerId==UserId);if(t is null)return NotFound();t.Title=r.Title.Trim();t.Description=r.Description;t.Status=r.Status;t.Priority=r.Priority;t.DueDateUtc=r.DueDateUtc;t.UpdatedAtUtc=DateTime.UtcNow;await db.SaveChangesAsync();return Ok(ToResponse(t));}
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id){var t=await db.Tasks.FirstOrDefaultAsync(x=>x.Id==id&&x.OwnerId==UserId);if(t is null)return NotFound();db.Tasks.Remove(t);await db.SaveChangesAsync();return NoContent();}
 static TaskResponse ToResponse(TaskItem t)=>new(t.Id,t.Title,t.Description,t.Status,t.Priority,t.DueDateUtc,t.CreatedAtUtc,t.UpdatedAtUtc);
}
