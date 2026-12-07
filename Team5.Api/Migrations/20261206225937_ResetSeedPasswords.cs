using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Team5.Api.Migrations
{
    /// <inheritdoc />
    public partial class ResetSeedPasswords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "A001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "I001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "I002",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "I003",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S002",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S003",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S004",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S005",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S006",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDH2QlGsmT3QVRx10hXl+ndHtKMeB+Ts5B6xJXixAOGjy6QIYVZzomHVvTM4Jj+SGw==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "A001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIxU8poWB16evbn2msINf7IOynL/8Vc35h1bUy+MOWCB8Ow3XCXeKro8veG6eRr5Yg==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "I001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAED7IDtNc/CUsaMlQR6LO9D9ZDpnBWzPCjnQZba41FTmZhA6QuHqK5LH0jo5aqGXM0g==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "I002",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEO/PS3jw/slCfEIgRON2OWkQCC15pmT85TUIxs6qEf3StRjeFv2IkafMyJx5OB7u9A==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "I003",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIW/Fit3KhQyK95h+Ql4hO2Dx1CbSYgk7wBMKVSF2AYD9pIk5xVM11uE2EpRSs71iQ==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S001",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIl+jr9aby/EX+rxXZUn//ET0il1Kv0RoyXSybawKOqUUDjUXFddWDm1Dh5zX4pDUw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S002",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEB3mloJXCSTEHZkTIfTqxCfiU+IlQHd6i1+545cZjHkzrjrZgq8YuxwvrNZAwopcfw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S003",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEALpe+eGIzOFo4pC1N0jaI0cw5vo267ALwaoJ94v3b3em+vMJTH7k43wl+YsY/iX7Q==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S004",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELqL92/IZHzC1ZVshf1Pxgq5EbrpmfxZ5dU6ujcPKQHW1+OefVL5JC8TWsd+/Eo+nw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S005",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEP7eKVigpZJZy2p7Er/r+89McYRTKpG78W6tPe7wRL1F7NqZYSz1Eajpz1JC4gSnHQ==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "S006",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEC3gaWYH1kt44+BHd4UCdbiHDwfQTpQTnm7lTgoNugGAMWr44uJu+zl/ZTsfFKTIVQ==");
        }
    }
}
