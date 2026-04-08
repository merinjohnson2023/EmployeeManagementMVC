using Microsoft.EntityFrameworkCore;
using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Salary).HasPrecision(18, 2);
            });

            // Seed data
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@company.com",
                    Phone = "1234567890",
                    Department = "IT",
                    Position = "Developer",
                    Salary = 75000,
                    HireDate = new DateTime(2023, 1, 15),
                    IsActive = true,
                    CreatedAt = new DateTime(2023, 1, 15)
                },
                new Employee
                {
                    Id = 2,
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@company.com",
                    Phone = "9876543210",
                    Department = "HR",
                    Position = "Manager",
                    Salary = 85000,
                    HireDate = new DateTime(2022, 6, 10),
                    IsActive = true,
                    CreatedAt = new DateTime(2022, 6, 10)
                }
            );
        }
    }
}