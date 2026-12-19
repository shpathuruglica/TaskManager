
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Entities;

namespace TaskManager.Api.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public DbSet<Project> Projects { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }

    public DbSet<ProjectMember> ProjectMembers { get; set; }

    public DbSet<Sprint> Sprints { get; set; }
    public DbSet<TaskComment> TaskComments { get; set; }
    public DbSet<TaskAttachment> TaskAttachments { get; set; }
    public DbSet<Label> Labels { get; set; }
    public DbSet<TaskLabel> TaskLabels { get; set; }
    public DbSet<ActivityLog> ActivityLogs { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<ProjectMember>()
    .HasIndex(pm => new { pm.ProjectId, pm.UserId })
    .IsUnique();


        builder.Entity<TaskLabel>()
    .HasIndex(tl => new { tl.TaskId, tl.LabelId })
    .IsUnique();

        builder.Entity<Project>()
        .HasOne(p => p.Owner)
        .WithMany()
        .HasForeignKey(p => p.OwnerId)
        .OnDelete(DeleteBehavior.Restrict);


    }

}