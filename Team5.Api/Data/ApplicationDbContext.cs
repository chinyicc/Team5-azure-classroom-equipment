using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Team5.Api.Enums;
using Team5.Api.Models;

namespace Team5.Api.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Resource> Resources { get; set; }

        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Resource)
                .WithMany(r => r.Reservations)
                .HasForeignKey(r => r.ResourceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne<ApplicationUser>()
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            //seed data for Resources
            modelBuilder.Entity<Resource>().HasData(

                //laptops
                new Resource { Id = 101, Name = "Dell Laptop", Description = "Dell Latitude 5440, 16 GB RAM", Capacity = null, Status = ResourceStatus.Available, Type = ResourceType.Laptop, CreatedAt = new DateTime(2024, 2, 1) },
                new Resource { Id = 102, Name = "Lenovo Laptop", Description = "Lenovo ThinkPad E14, 8 GB RAM", Capacity = null, Status = ResourceStatus.Available, Type = ResourceType.Laptop, CreatedAt = new DateTime(2023, 8, 15) },
                new Resource { Id = 103, Name = "HP Laptop", Description = "HP ProBook 450, 16 GB RAM", Capacity = null, Status = ResourceStatus.Available, Type = ResourceType.Laptop, CreatedAt = new DateTime(2025, 1, 23) },
                new Resource { Id = 104, Name = "Acer Laptop", Description = "Acer Aspire 5, 8 GB RAM", Capacity = null, Status = ResourceStatus.Maintenance, Type = ResourceType.Laptop, CreatedAt = new DateTime(2022, 6, 12) },
                new Resource { Id = 105, Name = "Asus Laptop", Description = "Asus VivoBook 15, 16 GB RAM", Capacity = null, Status = ResourceStatus.Available, Type = ResourceType.Laptop, CreatedAt = new DateTime(2024, 9, 5) },
                new Resource { Id = 106, Name = "Apple MacBook", Description = "MacBook Air M2, 8 GB RAM", Capacity = null, Status = ResourceStatus.Unavailable, Type = ResourceType.Laptop, CreatedAt = new DateTime(2023, 3, 17) },
                new Resource { Id = 107, Name = "Microsoft Surface Laptop", Description = "Microsoft Surface Laptop 5, 16 GB RAM", Capacity = null, Status = ResourceStatus.Maintenance, Type = ResourceType.Laptop, CreatedAt = new DateTime(2023, 11, 28) },
                new Resource { Id = 108, Name = "Dell Precision Laptop", Description = "Dell Precision 3581, 32 GB RAM", Capacity = null, Status = ResourceStatus.Available, Type = ResourceType.Laptop, CreatedAt = new DateTime(2026, 4, 10) },

                //projectors
                new Resource { Id = 201, Name = "Epson Projector", Description = "Epson PowerLite X49", Capacity = null, Status = ResourceStatus.Available, Type = ResourceType.Projector, CreatedAt = new DateTime(2021, 8, 19) },
                new Resource { Id = 202, Name = "BenQ Projector", Description = "BenQ MH560 Full HD projector", Capacity = null, Status = ResourceStatus.Unavailable, Type = ResourceType.Projector, CreatedAt = new DateTime(2022, 10, 7) },
                new Resource { Id = 203, Name = "ViewSonic Projector", Description = "ViewSonic PA503S classroom projector", Capacity = null, Status = ResourceStatus.Maintenance, Type = ResourceType.Projector, CreatedAt = new DateTime(2019, 5, 14) },
                new Resource { Id = 204, Name = "Optoma Projector", Description = "Optoma HD146X presentation projector", Capacity = null, Status = ResourceStatus.Available, Type = ResourceType.Projector, CreatedAt = new DateTime(2024, 7, 22) },
                new Resource { Id = 205, Name = "Acer Projector", Description = "Acer X1328WH classroom projector", Capacity = null, Status = ResourceStatus.Unavailable, Type = ResourceType.Projector, CreatedAt = new DateTime(2025, 2, 11) },

                //classrooms
                new Resource { Id = 301, Name = "Computer Lab A", Description = "Floor 1, Computer lab class number A-101", Capacity = 35, Status = ResourceStatus.Available, Type = ResourceType.Classroom, CreatedAt = new DateTime(2019, 8, 20) },
                new Resource { Id = 302, Name = "Theory Room A", Description = "Floor 1, Theory room A-169", Capacity = 60, Status = ResourceStatus.Available, Type = ResourceType.Classroom, CreatedAt = new DateTime(2020, 1, 13) },
                new Resource { Id = 303, Name = "Examination Room C", Description = "Floor 3, Examination room C-306", Capacity = 20, Status = ResourceStatus.Unavailable, Type = ResourceType.Classroom, CreatedAt = new DateTime(2021, 4, 26) },
                new Resource { Id = 304, Name = "Computer Lab B", Description = "Floor 2, Computer lab class number B-205", Capacity = 30, Status = ResourceStatus.Available, Type = ResourceType.Classroom, CreatedAt = new DateTime(2022, 8, 16) },
                new Resource { Id = 305, Name = "Theory Room B", Description = "Floor 2, Theory room B-210", Capacity = 45, Status = ResourceStatus.Available, Type = ResourceType.Classroom, CreatedAt = new DateTime(2020, 9, 3) },
                new Resource { Id = 306, Name = "Networking Lab", Description = "Floor 2, Networking laboratory B-215", Capacity = 25, Status = ResourceStatus.Maintenance, Type = ResourceType.Classroom, CreatedAt = new DateTime(2023, 5, 29) },
                new Resource { Id = 307, Name = "Multimedia Classroom", Description = "Floor 3, Multimedia classroom C-310", Capacity = 30, Status = ResourceStatus.Available, Type = ResourceType.Classroom, CreatedAt = new DateTime(2024, 11, 8) },
                new Resource { Id = 308, Name = "Examination Room A", Description = "Floor1,Examination room A-120", Capacity = 50, Status = ResourceStatus.Available, Type = ResourceType.Classroom, CreatedAt = new DateTime(2019, 10, 21) },
                new Resource { Id = 309, Name = "Programming Lab", Description = "Floor 3, Programming laboratory C-315", Capacity = 35, Status = ResourceStatus.Available, Type = ResourceType.Classroom, CreatedAt = new DateTime(2025, 8, 25) },
                new Resource { Id = 310, Name = "Theory Room C", Description = "Floor 3, Theory room C-320", Capacity = 40, Status = ResourceStatus.Unavailable, Type = ResourceType.Classroom, CreatedAt = new DateTime(2021, 12, 6) },

                //tablets
                new Resource { Id = 401, Name = "Apple Tablet", Description = "Apple iPad 10th Generation, 64 GB", Capacity = null, Status = ResourceStatus.Unavailable, Type = ResourceType.Tablet, CreatedAt = new DateTime(2023, 2, 18) },
                new Resource { Id = 402, Name = "Samsung Tablet", Description = "Samsung Galaxy Tab S9, 128 GB", Capacity = null, Status = ResourceStatus.Available, Type = ResourceType.Tablet, CreatedAt = new DateTime(2024, 4, 9) },
                new Resource { Id = 403, Name = "Lenovo Tablet", Description = "Lenovo Tab M10, 64 GB", Capacity = null, Status = ResourceStatus.Available, Type = ResourceType.Tablet, CreatedAt = new DateTime(2022, 7, 30) },
                new Resource { Id = 404, Name = "Apple iPad Air", Description = "Apple iPad Air 5th Generation, 64 GB", Capacity = null, Status = ResourceStatus.Maintenance, Type = ResourceType.Tablet, CreatedAt = new DateTime(2023, 6, 14) },

                //simulation rooms 
                new Resource
                {
                    Id = 501,
                    Name = "Simulation Room A",
                    Description = "Floor 2, Simulation room B-220",
                    Type = ResourceType.SimulationRoom,
                    Capacity = 12,
                    Status = ResourceStatus.Available,
                    CreatedAt = new DateTime(2026, 9, 1)
                }
            );

            // Seed Identity roles
            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "Role-STUDENT",
                    Name = "Student",
                    NormalizedName = "STUDENT",
                    ConcurrencyStamp = "Role-STUDENT"
                },
                new IdentityRole
                {
                    Id = "Role-INSTRUCTOR",
                    Name = "Instructor",
                    NormalizedName = "INSTRUCTOR",
                    ConcurrencyStamp = "Role-INSTRUCTOR"
                },
                new IdentityRole
                {
                    Id = "Role-ADMIN",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "Role-ADMIN"
                }
            );

            // Assign roles to seeded users
            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
                // Students
                new IdentityUserRole<string> { UserId = "S001", RoleId = "Role-STUDENT" },
                new IdentityUserRole<string> { UserId = "S002", RoleId = "Role-STUDENT" },
                new IdentityUserRole<string> { UserId = "S003", RoleId = "Role-STUDENT" },
                new IdentityUserRole<string> { UserId = "S004", RoleId = "Role-STUDENT" },
                new IdentityUserRole<string> { UserId = "S005", RoleId = "Role-STUDENT" },
                new IdentityUserRole<string> { UserId = "S006", RoleId = "Role-STUDENT" },

                // Instructors
                new IdentityUserRole<string> { UserId = "I001", RoleId = "Role-INSTRUCTOR" },
                new IdentityUserRole<string> { UserId = "I002", RoleId = "Role-INSTRUCTOR" },
                new IdentityUserRole<string> { UserId = "I003", RoleId = "Role-INSTRUCTOR" },

                // Administrator
                new IdentityUserRole<string> { UserId = "A001", RoleId = "Role-ADMIN" }
            );

            //seed data for users
            modelBuilder.Entity<ApplicationUser>().HasData(

                // Students
                new ApplicationUser { Id = "S001", FullName = "Emma Wilson", UserName = "emma.wilson@example.com", Email = "emma.wilson@example.com", NormalizedUserName = "EMMA.WILSON@EXAMPLE.COM", NormalizedEmail = "EMMA.WILSON@EXAMPLE.COM", PasswordHash = "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==", SecurityStamp = "SEC-S001", ConcurrencyStamp = "CON-S001", IsActive = true, LockoutEnabled = true, CreatedAt = new DateTime(2024, 9, 1) },
                new ApplicationUser { Id = "S002", FullName = "Liam Martin", UserName = "liam.martin@example.com", Email = "liam.martin@example.com", NormalizedUserName = "LIAM.MARTIN@EXAMPLE.COM", NormalizedEmail = "LIAM.MARTIN@EXAMPLE.COM", PasswordHash = "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==", SecurityStamp = "SEC-S002", ConcurrencyStamp = "CON-S002", IsActive = true, LockoutEnabled = true, CreatedAt = new DateTime(2026, 9, 1) },
                new ApplicationUser { Id = "S003", FullName = "Olivia Brown", UserName = "olivia.brown@example.com", Email = "olivia.brown@example.com", NormalizedUserName = "OLIVIA.BROWN@EXAMPLE.COM", NormalizedEmail = "OLIVIA.BROWN@EXAMPLE.COM", PasswordHash = "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==", SecurityStamp = "SEC-S003", ConcurrencyStamp = "CON-S003", IsActive = true, LockoutEnabled = true, CreatedAt = new DateTime(2025, 9, 2) },
                new ApplicationUser { Id = "S004", FullName = "Noah Taylor", UserName = "noah.taylor@example.com", Email = "noah.taylor@example.com", NormalizedUserName = "NOAH.TAYLOR@EXAMPLE.COM", NormalizedEmail = "NOAH.TAYLOR@EXAMPLE.COM", PasswordHash = "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==", SecurityStamp = "SEC-S004", ConcurrencyStamp = "CON-S004", IsActive = true, LockoutEnabled = true, CreatedAt = new DateTime(2026, 9, 2) },
                new ApplicationUser { Id = "S005", FullName = "Sophia Lee", UserName = "sophia.lee@example.com", Email = "sophia.lee@example.com", NormalizedUserName = "SOPHIA.LEE@EXAMPLE.COM", NormalizedEmail = "SOPHIA.LEE@EXAMPLE.COM", PasswordHash = "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==", SecurityStamp = "SEC-S005", ConcurrencyStamp = "CON-S005", IsActive = true, LockoutEnabled = true, CreatedAt = new DateTime(2026, 9, 3) },
                new ApplicationUser { Id = "S006", FullName = "Lucas Clark", UserName = "lucas.clark@example.com", Email = "lucas.clark@example.com", NormalizedUserName = "LUCAS.CLARK@EXAMPLE.COM", NormalizedEmail = "LUCAS.CLARK@EXAMPLE.COM", PasswordHash = "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==", SecurityStamp = "SEC-S006", ConcurrencyStamp = "CON-S006", IsActive = true, LockoutEnabled = true, CreatedAt = new DateTime(2026, 9, 4) },

                // Instructors
                new ApplicationUser { Id = "I001", FullName = "Daniel Anderson", UserName = "daniel.anderson@example.com", Email = "daniel.anderson@example.com", NormalizedUserName = "DANIEL.ANDERSON@EXAMPLE.COM", NormalizedEmail = "DANIEL.ANDERSON@EXAMPLE.COM", PasswordHash = "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==", SecurityStamp = "SEC-I001", ConcurrencyStamp = "CON-I001", IsActive = true, LockoutEnabled = true, CreatedAt = new DateTime(2020, 8, 20) },
                new ApplicationUser { Id = "I002", FullName = "Sarah Thomas", UserName = "sarah.thomas@example.com", Email = "sarah.thomas@example.com", NormalizedUserName = "SARAH.THOMAS@EXAMPLE.COM", NormalizedEmail = "SARAH.THOMAS@EXAMPLE.COM", PasswordHash = "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==", SecurityStamp = "SEC-I002", ConcurrencyStamp = "CON-I002", IsActive = true, LockoutEnabled = true, CreatedAt = new DateTime(2026, 8, 20) },
                new ApplicationUser { Id = "I003", FullName = "Michael Robinson", UserName = "michael.robinson@example.com", Email = "michael.robinson@example.com", NormalizedUserName = "MICHAEL.ROBINSON@EXAMPLE.COM", NormalizedEmail = "MICHAEL.ROBINSON@EXAMPLE.COM", PasswordHash = "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==", SecurityStamp = "SEC-I003", ConcurrencyStamp = "CON-I003", IsActive = true, LockoutEnabled = true, CreatedAt = new DateTime(2015, 8, 21) },

                // Admin
                new ApplicationUser { Id = "A001", FullName = "Alex Morgan", UserName = "alex.morgan@example.com", Email = "alex.morgan@example.com", NormalizedUserName = "ALEX.MORGAN@EXAMPLE.COM", NormalizedEmail = "ALEX.MORGAN@EXAMPLE.COM", PasswordHash = "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==", SecurityStamp = "SEC-A001", ConcurrencyStamp = "CON-A001", IsActive = true, LockoutEnabled = true, CreatedAt = new DateTime(2008, 8, 15) }
            );


            //seed data for Reservations
            modelBuilder.Entity<Reservation>().HasData(

                //confirmed reservations
                new Reservation { Id = 1, ResourceId = 101, UserId = "S001", StartTime = new DateTime(2026, 12, 7, 14, 0, 0), EndTime = new DateTime(2026, 12, 7, 16, 0, 0), Status = ReservationStatus.Confirmed, CreatedAt = new DateTime(2026, 12, 1), CancelledAt = null, ReturnedAt = null },
                new Reservation { Id = 2, ResourceId = 102, UserId = "S002", StartTime = new DateTime(2026, 12, 7, 15, 0, 0), EndTime = new DateTime(2026, 12, 7, 17, 0, 0), Status = ReservationStatus.Confirmed, CreatedAt = new DateTime(2026, 12, 1), CancelledAt = null, ReturnedAt = null },
                new Reservation { Id = 3, ResourceId = 301, UserId = "I001", StartTime = new DateTime(2026, 12, 8, 13, 0, 0), EndTime = new DateTime(2026, 12, 8, 16, 0, 0), Status = ReservationStatus.Confirmed, CreatedAt = new DateTime(2026, 12, 2), CancelledAt = null, ReturnedAt = null },
                new Reservation { Id = 4, ResourceId = 201, UserId = "I002", StartTime = new DateTime(2026, 12, 8, 15, 0, 0), EndTime = new DateTime(2026, 12, 8, 17, 0, 0), Status = ReservationStatus.Confirmed, CreatedAt = new DateTime(2026, 12, 2), CancelledAt = null, ReturnedAt = null },
                new Reservation { Id = 5, ResourceId = 402, UserId = "S003", StartTime = new DateTime(2026, 12, 9, 14, 0, 0), EndTime = new DateTime(2026, 12, 9, 17, 0, 0), Status = ReservationStatus.Confirmed, CreatedAt = new DateTime(2026, 12, 3), CancelledAt = null, ReturnedAt = null },
                new Reservation { Id = 6, ResourceId = 302, UserId = "I003", StartTime = new DateTime(2026, 12, 9, 13, 0, 0), EndTime = new DateTime(2026, 12, 9, 15, 0, 0), Status = ReservationStatus.Confirmed, CreatedAt = new DateTime(2026, 12, 3), CancelledAt = null, ReturnedAt = null },

                //cancelled reservations
                new Reservation { Id = 7, ResourceId = 103, UserId = "S004", StartTime = new DateTime(2026, 12, 7, 13, 0, 0), EndTime = new DateTime(2026, 12, 7, 15, 0, 0), Status = ReservationStatus.Cancelled, CreatedAt = new DateTime(2026, 12, 1), CancelledAt = new DateTime(2026, 12, 2), ReturnedAt = null },
                new Reservation { Id = 8, ResourceId = 304, UserId = "I001", StartTime = new DateTime(2026, 12, 8, 14, 0, 0), EndTime = new DateTime(2026, 12, 8, 16, 0, 0), Status = ReservationStatus.Cancelled, CreatedAt = new DateTime(2026, 12, 1), CancelledAt = new DateTime(2026, 12, 3), ReturnedAt = null },
                new Reservation { Id = 9, ResourceId = 403, UserId = "S005", StartTime = new DateTime(2026, 12, 9, 13, 0, 0), EndTime = new DateTime(2026, 12, 9, 15, 0, 0), Status = ReservationStatus.Cancelled, CreatedAt = new DateTime(2026, 12, 2), CancelledAt = new DateTime(2026, 12, 3), ReturnedAt = null },
                new Reservation { Id = 10, ResourceId = 202, UserId = "I002", StartTime = new DateTime(2026, 12, 10, 14, 0, 0), EndTime = new DateTime(2026, 12, 10, 16, 0, 0), Status = ReservationStatus.Cancelled, CreatedAt = new DateTime(2026, 12, 2), CancelledAt = new DateTime(2026, 12, 4), ReturnedAt = null },

                //completed reservations
                new Reservation { Id = 11, ResourceId = 101, UserId = "S001", StartTime = new DateTime(2026, 11, 20, 13, 0, 0), EndTime = new DateTime(2026, 11, 20, 15, 0, 0), Status = ReservationStatus.Completed, CreatedAt = new DateTime(2026, 11, 18), CancelledAt = null, ReturnedAt = new DateTime(2026, 11, 20, 14, 55, 0) },
                new Reservation { Id = 12, ResourceId = 102, UserId = "S002", StartTime = new DateTime(2026, 11, 23, 14, 0, 0), EndTime = new DateTime(2026, 11, 23, 16, 0, 0), Status = ReservationStatus.Completed, CreatedAt = new DateTime(2026, 11, 21), CancelledAt = null, ReturnedAt = new DateTime(2026, 11, 23, 16, 0, 0) },
                new Reservation { Id = 13, ResourceId = 201, UserId = "I001", StartTime = new DateTime(2026, 11, 24, 13, 0, 0), EndTime = new DateTime(2026, 11, 24, 15, 0, 0), Status = ReservationStatus.Completed, CreatedAt = new DateTime(2026, 11, 22), CancelledAt = null, ReturnedAt = new DateTime(2026, 11, 24, 14, 50, 0) },
                new Reservation { Id = 14, ResourceId = 402, UserId = "S003", StartTime = new DateTime(2026, 11, 25, 14, 0, 0), EndTime = new DateTime(2026, 11, 25, 17, 0, 0), Status = ReservationStatus.Completed, CreatedAt = new DateTime(2026, 11, 23), CancelledAt = null, ReturnedAt = new DateTime(2026, 11, 25, 16, 45, 0) },
                new Reservation { Id = 15, ResourceId = 105, UserId = "S006", StartTime = new DateTime(2026, 11, 26, 13, 0, 0), EndTime = new DateTime(2026, 11, 26, 15, 0, 0), Status = ReservationStatus.Completed, CreatedAt = new DateTime(2026, 11, 24), CancelledAt = null, ReturnedAt = new DateTime(2026, 11, 26, 15, 0, 0) }
            );
        }
    }
}
