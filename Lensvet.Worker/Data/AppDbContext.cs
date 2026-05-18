using Microsoft.EntityFrameworkCore;
using Lensvet.Worker.Models;

namespace Lensvet.Worker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        // Автоматически создаст БД если её нет
        Database.EnsureCreated();
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<RepairRequest> RepairRequests { get; set; }
    public DbSet<RequestType> RequestTypes { get; set; }
    public DbSet<RequestStatus> RequestStatuses { get; set; }
    public DbSet<District> Districts { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Specialization> Specializations { get; set; }
    public DbSet<Equipment> Equipment { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<RequestComment> RequestComments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Указываем точные имена таблиц
        modelBuilder.Entity<RepairRequest>().ToTable("RepairRequests");
        modelBuilder.Entity<Employee>().ToTable("Employees");
        modelBuilder.Entity<RequestType>().ToTable("RequestTypes");
        modelBuilder.Entity<RequestStatus>().ToTable("RequestStatuses");
        modelBuilder.Entity<District>().ToTable("Districts");
        modelBuilder.Entity<Vehicle>().ToTable("Vehicles");
        modelBuilder.Entity<Specialization>().ToTable("Specializations");
        modelBuilder.Entity<Equipment>().ToTable("Equipment");
        modelBuilder.Entity<Notification>().ToTable("Notifications");
        modelBuilder.Entity<RequestComment>().ToTable("RequestComments");
    }
}