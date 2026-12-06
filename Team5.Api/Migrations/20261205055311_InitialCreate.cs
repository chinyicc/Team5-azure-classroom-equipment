using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Team5.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Resources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: true),
                    Specifications = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResourceId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReturnedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Resources_ResourceId",
                        column: x => x.ResourceId,
                        principalTable: "Resources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FullName", "IsActive", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "A001", 0, "CON-A001", new DateTime(2008, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "alex.morgan@example.com", false, "Alex Morgan", true, false, null, "ALEX.MORGAN@EXAMPLE.COM", "ALEX.MORGAN@EXAMPLE.COM", null, null, false, 2, "SEC-A001", false, "alex.morgan@example.com" },
                    { "I001", 0, "CON-I001", new DateTime(2020, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "daniel.anderson@example.com", false, "Daniel Anderson", true, false, null, "DANIEL.ANDERSON@EXAMPLE.COM", "DANIEL.ANDERSON@EXAMPLE.COM", null, null, false, 1, "SEC-I001", false, "daniel.anderson@example.com" },
                    { "I002", 0, "CON-I002", new DateTime(2026, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "sarah.thomas@example.com", false, "Sarah Thomas", true, false, null, "SARAH.THOMAS@EXAMPLE.COM", "SARAH.THOMAS@EXAMPLE.COM", null, null, false, 1, "SEC-I002", false, "sarah.thomas@example.com" },
                    { "I003", 0, "CON-I003", new DateTime(2015, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "michael.robinson@example.com", false, "Michael Robinson", true, false, null, "MICHAEL.ROBINSON@EXAMPLE.COM", "MICHAEL.ROBINSON@EXAMPLE.COM", null, null, false, 1, "SEC-I003", false, "michael.robinson@example.com" },
                    { "S001", 0, "CON-S001", new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "emma.wilson@example.com", false, "Emma Wilson", true, false, null, "EMMA.WILSON@EXAMPLE.COM", "EMMA.WILSON@EXAMPLE.COM", null, null, false, 0, "SEC-S001", false, "emma.wilson@example.com" },
                    { "S002", 0, "CON-S002", new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "liam.martin@example.com", false, "Liam Martin", true, false, null, "LIAM.MARTIN@EXAMPLE.COM", "LIAM.MARTIN@EXAMPLE.COM", null, null, false, 0, "SEC-S002", false, "liam.martin@example.com" },
                    { "S003", 0, "CON-S003", new DateTime(2025, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "olivia.brown@example.com", false, "Olivia Brown", true, false, null, "OLIVIA.BROWN@EXAMPLE.COM", "OLIVIA.BROWN@EXAMPLE.COM", null, null, false, 0, "SEC-S003", false, "olivia.brown@example.com" },
                    { "S004", 0, "CON-S004", new DateTime(2026, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "noah.taylor@example.com", false, "Noah Taylor", true, false, null, "NOAH.TAYLOR@EXAMPLE.COM", "NOAH.TAYLOR@EXAMPLE.COM", null, null, false, 0, "SEC-S004", false, "noah.taylor@example.com" },
                    { "S005", 0, "CON-S005", new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "sophia.lee@example.com", false, "Sophia Lee", true, false, null, "SOPHIA.LEE@EXAMPLE.COM", "SOPHIA.LEE@EXAMPLE.COM", null, null, false, 0, "SEC-S005", false, "sophia.lee@example.com" },
                    { "S006", 0, "CON-S006", new DateTime(2026, 9, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "lucas.clark@example.com", false, "Lucas Clark", true, false, null, "LUCAS.CLARK@EXAMPLE.COM", "LUCAS.CLARK@EXAMPLE.COM", null, null, false, 0, "SEC-S006", false, "lucas.clark@example.com" }
                });

            migrationBuilder.InsertData(
                table: "Resources",
                columns: new[] { "Id", "Capacity", "CreatedAt", "Description", "IsDeleted", "Name", "Specifications", "Status", "Type" },
                values: new object[,]
                {
                    { 101, null, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dell Latitude 5440, 16 GB RAM", false, "Dell Laptop", null, 0, 2 },
                    { 102, null, new DateTime(2023, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lenovo ThinkPad E14, 8 GB RAM", false, "Lenovo Laptop", null, 0, 2 },
                    { 103, null, new DateTime(2025, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "HP ProBook 450, 16 GB RAM", false, "HP Laptop", null, 0, 2 },
                    { 104, null, new DateTime(2022, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Acer Aspire 5, 8 GB RAM", false, "Acer Laptop", null, 2, 2 },
                    { 105, null, new DateTime(2024, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Asus VivoBook 15, 16 GB RAM", false, "Asus Laptop", null, 0, 2 },
                    { 106, null, new DateTime(2023, 3, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "MacBook Air M2, 8 GB RAM", false, "Apple MacBook", null, 1, 2 },
                    { 107, null, new DateTime(2023, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Microsoft Surface Laptop 5, 16 GB RAM", false, "Microsoft Surface Laptop", null, 2, 2 },
                    { 108, null, new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dell Precision 3581, 32 GB RAM", false, "Dell Precision Laptop", null, 0, 2 },
                    { 201, null, new DateTime(2021, 8, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Epson PowerLite X49", false, "Epson Projector", null, 0, 4 },
                    { 202, null, new DateTime(2022, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "BenQ MH560 Full HD projector", false, "BenQ Projector", null, 1, 4 },
                    { 203, null, new DateTime(2019, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "ViewSonic PA503S classroom projector", false, "ViewSonic Projector", null, 2, 4 },
                    { 204, null, new DateTime(2024, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Optoma HD146X presentation projector", false, "Optoma Projector", null, 0, 4 },
                    { 205, null, new DateTime(2025, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Acer X1328WH classroom projector", false, "Acer Projector", null, 1, 4 },
                    { 301, 35, new DateTime(2019, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Floor 1, Computer lab class number A-101", false, "Computer Lab A", null, 0, 0 },
                    { 302, 60, new DateTime(2020, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Floor 1, Theory room A-169", false, "Theory Room A", null, 0, 0 },
                    { 303, 20, new DateTime(2021, 4, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Floor 3, Examination room C-306", false, "Examination Room C", null, 1, 0 },
                    { 304, 30, new DateTime(2022, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Floor 2, Computer lab class number B-205", false, "Computer Lab B", null, 0, 0 },
                    { 305, 45, new DateTime(2020, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Floor 2, Theory room B-210", false, "Theory Room B", null, 0, 0 },
                    { 306, 25, new DateTime(2023, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Floor 2, Networking laboratory B-215", false, "Networking Lab", null, 2, 0 },
                    { 307, 30, new DateTime(2024, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Floor 3, Multimedia classroom C-310", false, "Multimedia Classroom", null, 0, 0 },
                    { 308, 50, new DateTime(2019, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Floor1,Examination room A-120", false, "Examination Room A", null, 0, 0 },
                    { 309, 35, new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Floor 3, Programming laboratory C-315", false, "Programming Lab", null, 0, 0 },
                    { 310, 40, new DateTime(2021, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Floor 3, Theory room C-320", false, "Theory Room C", null, 1, 0 },
                    { 401, null, new DateTime(2023, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Apple iPad 10th Generation, 64 GB", false, "Apple Tablet", null, 1, 3 },
                    { 402, null, new DateTime(2024, 4, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Samsung Galaxy Tab S9, 128 GB", false, "Samsung Tablet", null, 0, 3 },
                    { 403, null, new DateTime(2022, 7, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lenovo Tab M10, 64 GB", false, "Lenovo Tablet", null, 0, 3 },
                    { 404, null, new DateTime(2023, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Apple iPad Air 5th Generation, 64 GB", false, "Apple iPad Air", null, 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "Id", "CancelledAt", "CreatedAt", "EndTime", "ResourceId", "ReturnedAt", "StartTime", "Status", "UserId" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 16, 0, 0, 0, DateTimeKind.Unspecified), 101, null, new DateTime(2026, 12, 7, 14, 0, 0, 0, DateTimeKind.Unspecified), 0, "S001" },
                    { 2, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 17, 0, 0, 0, DateTimeKind.Unspecified), 102, null, new DateTime(2026, 12, 7, 15, 0, 0, 0, DateTimeKind.Unspecified), 0, "S002" },
                    { 3, null, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 16, 0, 0, 0, DateTimeKind.Unspecified), 301, null, new DateTime(2026, 12, 8, 13, 0, 0, 0, DateTimeKind.Unspecified), 0, "I001" },
                    { 4, null, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 17, 0, 0, 0, DateTimeKind.Unspecified), 201, null, new DateTime(2026, 12, 8, 15, 0, 0, 0, DateTimeKind.Unspecified), 0, "I002" },
                    { 5, null, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 17, 0, 0, 0, DateTimeKind.Unspecified), 402, null, new DateTime(2026, 12, 9, 14, 0, 0, 0, DateTimeKind.Unspecified), 0, "S003" },
                    { 6, null, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 15, 0, 0, 0, DateTimeKind.Unspecified), 302, null, new DateTime(2026, 12, 9, 13, 0, 0, 0, DateTimeKind.Unspecified), 0, "I003" },
                    { 7, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 7, 15, 0, 0, 0, DateTimeKind.Unspecified), 103, null, new DateTime(2026, 12, 7, 13, 0, 0, 0, DateTimeKind.Unspecified), 1, "S004" },
                    { 8, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 16, 0, 0, 0, DateTimeKind.Unspecified), 304, null, new DateTime(2026, 12, 8, 14, 0, 0, 0, DateTimeKind.Unspecified), 1, "I001" },
                    { 9, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 15, 0, 0, 0, DateTimeKind.Unspecified), 403, null, new DateTime(2026, 12, 9, 13, 0, 0, 0, DateTimeKind.Unspecified), 1, "S005" },
                    { 10, new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 10, 16, 0, 0, 0, DateTimeKind.Unspecified), 202, null, new DateTime(2026, 12, 10, 14, 0, 0, 0, DateTimeKind.Unspecified), 1, "I002" },
                    { 11, null, new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 15, 0, 0, 0, DateTimeKind.Unspecified), 101, new DateTime(2026, 11, 20, 14, 55, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 13, 0, 0, 0, DateTimeKind.Unspecified), 2, "S001" },
                    { 12, null, new DateTime(2026, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 16, 0, 0, 0, DateTimeKind.Unspecified), 102, new DateTime(2026, 11, 23, 16, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 23, 14, 0, 0, 0, DateTimeKind.Unspecified), 2, "S002" },
                    { 13, null, new DateTime(2026, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 15, 0, 0, 0, DateTimeKind.Unspecified), 201, new DateTime(2026, 11, 24, 14, 50, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 13, 0, 0, 0, DateTimeKind.Unspecified), 2, "I001" },
                    { 14, null, new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 17, 0, 0, 0, DateTimeKind.Unspecified), 402, new DateTime(2026, 11, 25, 16, 45, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 14, 0, 0, 0, DateTimeKind.Unspecified), 2, "S003" },
                    { 15, null, new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 15, 0, 0, 0, DateTimeKind.Unspecified), 105, new DateTime(2026, 11, 26, 15, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 13, 0, 0, 0, DateTimeKind.Unspecified), 2, "S006" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_ResourceId",
                table: "Reservations",
                column: "ResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_UserId",
                table: "Reservations",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Resources");
        }
    }
}
