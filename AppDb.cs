using Microsoft.EntityFrameworkCore;

namespace TaskManager;

public class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    // prevent cascade delete issue with two foreign keys to Users
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<TaskItem>().HasOne(t => t.Creator).WithMany().HasForeignKey(t => t.CreatorId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<TaskItem>().HasOne(t => t.Assignee).WithMany().HasForeignKey(t => t.AssigneeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<TaskItem>().Property(t => t.Deadline).HasColumnType("date");
    }
}
