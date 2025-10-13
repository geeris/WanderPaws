using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WanderPaws.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialPetTableSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PetAges",
                columns: new[] { "Id", "DeletedAt", "ModifiedAt", "Name" },
                values: new object[,]
                {
                    { 1, null, null, "Puppy" },
                    { 2, null, null, "Young" },
                    { 3, null, null, "Adult" },
                    { 4, null, null, "Senior" }
                });

            migrationBuilder.InsertData(
                table: "PetGenders",
                columns: new[] { "Id", "DeletedAt", "ModifiedAt", "Name" },
                values: new object[,]
                {
                    { 1, null, null, "Male" },
                    { 2, null, null, "Female" },
                    { 3, null, null, "Unknown" }
                });

            migrationBuilder.InsertData(
                table: "PetSizes",
                columns: new[] { "Id", "DeletedAt", "ModifiedAt", "Name" },
                values: new object[,]
                {
                    { 1, null, null, "Small" },
                    { 2, null, null, "Medium" },
                    { 3, null, null, "Large" },
                    { 4, null, null, "Extra Large" }
                });

            migrationBuilder.InsertData(
                table: "PetTypes",
                columns: new[] { "Id", "DeletedAt", "ModifiedAt", "Name" },
                values: new object[,]
                {
                    { 1, null, null, "Dog" },
                    { 2, null, null, "Cat" },
                    { 3, null, null, "Bird" }
                });

            migrationBuilder.InsertData(
                table: "Breeds",
                columns: new[] { "Id", "DeletedAt", "ModifiedAt", "Name", "PetTypeId" },
                values: new object[,]
                {
                    { 1, null, null, "Labrador Retriever", 1 },
                    { 2, null, null, "German Shepherd", 1 },
                    { 3, null, null, "Golden Retriever", 1 },
                    { 6, null, null, "Mixed Breed", 1 },
                    { 7, null, null, "Unknown", 1 },
                    { 8, null, null, "Domestic Shorthair", 2 },
                    { 9, null, null, "Persian", 2 },
                    { 10, null, null, "Siamese", 2 },
                    { 11, null, null, "Maine Coon", 2 },
                    { 13, null, null, "Mixed Breed", 2 },
                    { 14, null, null, "Unknown", 2 },
                    { 15, null, null, "Budgerigar (Parakeet)", 3 },
                    { 16, null, null, "Canary", 3 },
                    { 19, null, null, "Parrot", 3 },
                    { 20, null, null, "Unknown", 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Breeds",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "PetAges",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PetAges",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PetAges",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PetAges",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "PetGenders",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PetGenders",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PetGenders",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PetSizes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PetSizes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PetSizes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PetSizes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "PetTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PetTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PetTypes",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
