using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KayPic.Migrations
{
    /// <inheritdoc />
    public partial class AddOrganizationTypeAndManager : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ts_name",
                table: "TeamSeasons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "TeamSeasons",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "manager_id",
                table: "TeamSeasons",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "organization_type",
                table: "TeamSeasons",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TeamSeasons_manager_id",
                table: "TeamSeasons",
                column: "manager_id");

            migrationBuilder.AddForeignKey(
                name: "FK_TeamSeasons_TeamManagers_manager_id",
                table: "TeamSeasons",
                column: "manager_id",
                principalTable: "TeamManagers",
                principalColumn: "tm_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeamSeasons_TeamManagers_manager_id",
                table: "TeamSeasons");

            migrationBuilder.DropIndex(
                name: "IX_TeamSeasons_manager_id",
                table: "TeamSeasons");

            migrationBuilder.DropColumn(
                name: "description",
                table: "TeamSeasons");

            migrationBuilder.DropColumn(
                name: "manager_id",
                table: "TeamSeasons");

            migrationBuilder.DropColumn(
                name: "organization_type",
                table: "TeamSeasons");

            migrationBuilder.AlterColumn<string>(
                name: "ts_name",
                table: "TeamSeasons",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);
        }
    }
}
