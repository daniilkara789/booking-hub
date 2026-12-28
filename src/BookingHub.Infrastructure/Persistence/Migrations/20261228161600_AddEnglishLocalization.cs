using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEnglishLocalization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Specializations",
                newName: "Name_Ru");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Specialists",
                newName: "FullName_Ru");

            migrationBuilder.RenameColumn(
                name: "Bio",
                table: "Specialists",
                newName: "Bio_Ru");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Services",
                newName: "Name_Ru");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Services",
                newName: "Description_Ru");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Organizations",
                newName: "Name_Ru");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Organizations",
                newName: "Address_Ru");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Categories",
                newName: "Name_Ru");

            migrationBuilder.AddColumn<string>(
                name: "Name_En",
                table: "Specializations",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Bio_En",
                table: "Specialists",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullName_En",
                table: "Specialists",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description_En",
                table: "Services",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name_En",
                table: "Services",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address_En",
                table: "Organizations",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name_En",
                table: "Organizations",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name_En",
                table: "Categories",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name_En",
                table: "Specializations");

            migrationBuilder.DropColumn(
                name: "Bio_En",
                table: "Specialists");

            migrationBuilder.DropColumn(
                name: "FullName_En",
                table: "Specialists");

            migrationBuilder.DropColumn(
                name: "Description_En",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Name_En",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Address_En",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "Name_En",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "Name_En",
                table: "Categories");

            migrationBuilder.RenameColumn(
                name: "Name_Ru",
                table: "Specializations",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "FullName_Ru",
                table: "Specialists",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "Bio_Ru",
                table: "Specialists",
                newName: "Bio");

            migrationBuilder.RenameColumn(
                name: "Name_Ru",
                table: "Services",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Description_Ru",
                table: "Services",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "Name_Ru",
                table: "Organizations",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Address_Ru",
                table: "Organizations",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "Name_Ru",
                table: "Categories",
                newName: "Name");
        }
    }
}
