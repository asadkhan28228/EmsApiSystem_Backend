using EmsApiSystem.DAL.Entities;
using EMSDAL.Entities;
using EMSDAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EMSDAL.Context
{
    public class AppDbContext : DbContext
    {
        private readonly ICurrentUserService _currentUserService;

        public AppDbContext(
            DbContextOptions<AppDbContext> options,
            ICurrentUserService currentUserService)
            : base(options)
        {
            _currentUserService = currentUserService;
        }

        // DbSets

        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles { get; set; }

        // New RefreshTokens Table
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Designation> Designations { get; set; }

        public DbSet<Attendance> Attendances { get; set; }

        public DbSet<Leave> Leaves { get; set; }

        public DbSet<Payroll> Payrolls { get; set; }

        public DbSet<EmployeeDocument> EmployeeDocuments { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }


        // Automatic Audit Fields

        private void ApplyAuditFields()
        {
            var entries = ChangeTracker
                .Entries<IAuditableEntity>();

            var userId = _currentUserService.UserId;

            var currentTime = DateTime.UtcNow;

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = currentTime;

                    entry.Entity.CreatedBy = userId;
                }

                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = currentTime;

                    entry.Entity.UpdatedBy = userId;

                    entry.Property(x => x.CreatedAt)
                        .IsModified = false;

                    entry.Property(x => x.CreatedBy)
                        .IsModified = false;
                }
            }
        }


        // Synchronous SaveChanges

        public override int SaveChanges(
            bool acceptAllChangesOnSuccess)
        {
            ApplyAuditFields();

            return base.SaveChanges(
                acceptAllChangesOnSuccess);
        }


        // Asynchronous SaveChanges

        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            ApplyAuditFields();

            return base.SaveChangesAsync(
                acceptAllChangesOnSuccess,
                cancellationToken);
        }


        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Employee Soft Delete Filter

            modelBuilder.Entity<Employee>()
                .HasQueryFilter(e => !e.IsDeleted);

            // Unique User Email

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Unique Employee Email

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            // Unique Role Name

            modelBuilder.Entity<Role>()
                .HasIndex(r => r.Name)
                .IsUnique();

            // Role -> Users (One-to-Many)

            modelBuilder.Entity<User>()
                .HasOne(u => u.UserRole)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed Default Roles

            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    Id = 1,
                    Name = Constants.Roles.Admin
                },
                new Role
                {
                    Id = 2,
                    Name = Constants.Roles.HR
                },
                new Role
                {
                    Id = 3,
                    Name = Constants.Roles.Employee
                }
            );

            // Refresh Token Maximum Length

            modelBuilder.Entity<RefreshToken>()
                .Property(t => t.Token)
                .HasMaxLength(128)
                .IsRequired();

            // Unique Refresh Token

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(t => t.Token)
                .IsUnique();

            // User -> RefreshTokens (One-to-Many)

            modelBuilder.Entity<RefreshToken>()
                .HasOne(t => t.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User -> Employee (One-to-One)

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.User)
                .WithOne(u => u.Employee)
                .HasForeignKey<Employee>(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Employee -> Department

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany()
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // Employee -> Designation

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Designation)
                .WithMany()
                .HasForeignKey(e => e.DesignationId)
                .OnDelete(DeleteBehavior.NoAction);

            // Designation -> Department

            modelBuilder.Entity<Designation>()
                .HasOne(d => d.Department)
                .WithMany()
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // Employee -> Payroll

            modelBuilder.Entity<Payroll>()
                .HasOne(x => x.Employee)
                .WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Employee -> EmployeeDocument

            modelBuilder.Entity<EmployeeDocument>()
                .HasOne(ed => ed.Employee)
                .WithMany(e => e.EmployeeDocuments)
                .HasForeignKey(ed => ed.EmployeeId);

            // Only One Profile Picture Per Employee

            modelBuilder.Entity<EmployeeDocument>()
                .HasIndex(
                    ed => ed.EmployeeId,
                    "IX_EmployeeDocuments_Employee_ProfilePicture")
                .IsUnique()
                .HasFilter("[IsProfilePicture] = 1");
        }
    }
}