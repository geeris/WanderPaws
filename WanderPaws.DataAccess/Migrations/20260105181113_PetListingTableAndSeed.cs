using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WanderPaws.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class PetListingTableAndSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PetListingStatus",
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
                    table.PrimaryKey("PK_PetListingStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PetListingType",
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
                    table.PrimaryKey("PK_PetListingType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PetListing",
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
                    table.PrimaryKey("PK_PetListing", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PetListing_PetListingStatus_StatusId",
                        column: x => x.StatusId,
                        principalTable: "PetListingStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PetListing_PetListingType_TypeId",
                        column: x => x.TypeId,
                        principalTable: "PetListingType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PetListing_Pets_PetId",
                        column: x => x.PetId,
                        principalTable: "Pets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PetListing_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "PetListingStatus",
                columns: new[] { "Id", "DeletedAt", "ModifiedAt", "Name" },
                values: new object[,]
                {
                    { 1, null, null, "Active" },
                    { 2, null, null, "Resolved" },
                    { 3, null, null, "Closed" }
                });

            migrationBuilder.InsertData(
                table: "PetListingType",
                columns: new[] { "Id", "DeletedAt", "ModifiedAt", "Name" },
                values: new object[,]
                {
                    { 1, null, null, "Lost" },
                    { 2, null, null, "Found" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PetListing_PetId",
                table: "PetListing",
                column: "PetId");

            migrationBuilder.CreateIndex(
                name: "IX_PetListing_StatusId",
                table: "PetListing",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PetListing_TypeId",
                table: "PetListing",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PetListing_UserId",
                table: "PetListing",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PetListing");

            migrationBuilder.DropTable(
                name: "PetListingStatus");

            migrationBuilder.DropTable(
                name: "PetListingType");
        }
    }
}
