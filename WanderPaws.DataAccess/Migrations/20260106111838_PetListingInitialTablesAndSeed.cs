using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WanderPaws.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class PetListingInitialTablesAndSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PetListingStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PetListingStatuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PetListingTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PetListingTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PetListings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PetId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PetListings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PetListings_PetListingStatuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "PetListingStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PetListings_PetListingTypes_TypeId",
                        column: x => x.TypeId,
                        principalTable: "PetListingTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PetListings_Pets_PetId",
                        column: x => x.PetId,
                        principalTable: "Pets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PetListings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "PetListingStatuses",
                columns: new[] { "Id", "DeletedAt", "ModifiedAt", "Name" },
                values: new object[,]
                {
                    { 1, null, null, "Active" },
                    { 2, null, null, "Resolved" },
                    { 3, null, null, "Closed" }
                });

            migrationBuilder.InsertData(
                table: "PetListingTypes",
                columns: new[] { "Id", "DeletedAt", "ModifiedAt", "Name" },
                values: new object[,]
                {
                    { 1, null, null, "Lost" },
                    { 2, null, null, "Found" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PetListings_PetId",
                table: "PetListings",
                column: "PetId");

            migrationBuilder.CreateIndex(
                name: "IX_PetListings_StatusId",
                table: "PetListings",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PetListings_TypeId",
                table: "PetListings",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PetListings_UserId",
                table: "PetListings",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PetListings");

            migrationBuilder.DropTable(
                name: "PetListingStatuses");

            migrationBuilder.DropTable(
                name: "PetListingTypes");
        }
    }
}
