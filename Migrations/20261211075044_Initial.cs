using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Citites",
                columns: table => new
                {
                    cityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    cityName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citites", x => x.cityId);
                });

            migrationBuilder.InsertData(
                table: "Citites",
                columns: new[] { "cityId", "cityName" },
                values: new object[,]
                {
                    { new Guid("8eaacda8-fed3-4ea4-bd89-e5eb107cbd7a"), "London" },
                    { new Guid("af9e1d97-2859-4e17-b991-9ff5b2460417"), "New York" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Citites");
        }
    }
}
