using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Models;
namespace TaskManagerApi.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
 public DbSet<AppUser> Users => Set<AppUser>(); public DbSet<TaskItem> Tasks => Set<TaskItem>();
 protected override void OnModelCreating(ModelBuilder b)
 {
  b.Entity<AppUser>().HasIndex(u=>u.Email).IsUnique(); b.Entity<AppUser>().HasIndex(u=>u.UserName).IsUnique();
  b.Entity<TaskItem>().HasOne(t=>t.Owner).WithMany(u=>u.Tasks).HasForeignKey(t=>t.OwnerId).OnDelete(DeleteBehavior.Cascade);
  b.Entity<TaskItem>().Property(t=>t.Status).HasConversion<string>(); b.Entity<TaskItem>().Property(t=>t.Priority).HasConversion<string>();
 }
}
