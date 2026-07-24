using Microsoft.EntityFrameworkCore;
using PruebaVentusUlisesGlz.Domain.Entities;
using DomainTask = PruebaVentusUlisesGlz.Domain.Entities.Task;

namespace PruebaVentusUlisesGlz.Infrastructure.Data;

public class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
    {
    }
    public DbSet<DomainTask> Tasks { get; set; } = null!;
    public DbSet<TaskAudit> TaskAudits { get; set; } = null!;
    public DbSet<TaskStatusCatalog> TaskStatus { get; set; } = null!;
    public DbSet<TaskPriorityCatalog> TaskPriorities { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureTaskStatusCatalogEntity(modelBuilder);
        ConfigureTaskPriorityCatalogEntity(modelBuilder);
        ConfigureTaskEntity(modelBuilder);
        ConfigureTaskAuditEntity(modelBuilder);
        ConfigureUserEntity(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }
    private static void ConfigureTaskStatusCatalogEntity(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<TaskStatusCatalog>();
        entity.ToTable("TaskStatus");
        entity.HasKey(catalog => catalog.StatusId);
        entity.Property(catalog => catalog.StatusId).ValueGeneratedNever();
        entity.Property(catalog => catalog.Name).IsRequired().HasMaxLength(50);
        entity.HasData(
            new TaskStatusCatalog { StatusId = 1, Name = "Pendiente" },
            new TaskStatusCatalog { StatusId = 2, Name = "En Proceso" },
            new TaskStatusCatalog { StatusId = 3, Name = "Completada" });
    }
    private static void ConfigureTaskPriorityCatalogEntity(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<TaskPriorityCatalog>();
        entity.ToTable("TaskPriorities");
        entity.HasKey(catalog => catalog.PriorityId);
        entity.Property(catalog => catalog.PriorityId).ValueGeneratedNever();
        entity.Property(catalog => catalog.Name).IsRequired().HasMaxLength(50);
        entity.HasData(
            new TaskPriorityCatalog { PriorityId = 1, Name = "Baja" },
            new TaskPriorityCatalog { PriorityId = 2, Name = "Media" },
            new TaskPriorityCatalog { PriorityId = 3, Name = "Alta" });
    }
    private static void ConfigureTaskEntity(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<DomainTask>();
        entity.ToTable("Tasks", tb => tb.HasTrigger("TR_Tasks_Audit"));
        entity.HasKey(task => task.Id);
        entity.Property(task => task.Id).ValueGeneratedOnAdd();
        entity.Property(task => task.Title).IsRequired().HasMaxLength(200);
        entity.Property(task => task.Description).HasMaxLength(2000);
        entity.Property(task => task.PriorityId).IsRequired();
        entity.Property(task => task.CreatedAt).IsRequired();
        entity.Property(task => task.StatusId).IsRequired();
        entity.Property(task => task.AssignedUser).HasMaxLength(100);
        entity.HasOne(task => task.Status)
            .WithMany()
            .HasForeignKey(task => task.StatusId)
            .HasPrincipalKey(catalog => catalog.StatusId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(task => task.Priority)
            .WithMany()
            .HasForeignKey(task => task.PriorityId)
            .HasPrincipalKey(catalog => catalog.PriorityId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(task => task.StartDate);
        entity.HasIndex(task => task.EndDate);
        entity.HasIndex(task => task.DueDate);
        entity.HasIndex(task => task.AssignedUser);
    }
    private static void ConfigureTaskAuditEntity(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<TaskAudit>();
        entity.ToTable("TaskAudits");
        entity.HasKey(audit => audit.Id);
        entity.Property(audit => audit.Id).ValueGeneratedOnAdd();
        entity.Property(audit => audit.TaskId).IsRequired();
        entity.Property(audit => audit.Action).IsRequired().HasMaxLength(20).HasColumnType("varchar(20)");
        entity.Property(audit => audit.Title).HasMaxLength(200);
        entity.Property(audit => audit.AssignedUser).HasMaxLength(100);
        entity.Property(audit => audit.ModifiedBy).HasMaxLength(100);
        entity.Property(audit => audit.ModifiedDate).IsRequired().HasDefaultValueSql("GETDATE()");
    }
    private static void ConfigureUserEntity(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<User>();
        entity.ToTable("Users");
        entity.HasKey(user => user.Id);
        entity.Property(user => user.Id).ValueGeneratedOnAdd();
        entity.Property(user => user.Username).IsRequired().HasMaxLength(100);
        entity.Property(user => user.PasswordHash).IsRequired().HasMaxLength(500);
        entity.Property(user => user.Token).HasMaxLength(2000);
        entity.HasIndex(user => user.Username).IsUnique();
    }
}
