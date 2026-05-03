using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KayPic.Migrations
{
    /// <inheritdoc />
    public partial class UpdateChatMessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    message_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    team_season_id = table.Column<int>(type: "int", nullable: false),
                    sender_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sender_email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    message_content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sent_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.message_id);
                    table.ForeignKey(
                        name: "FK_ChatMessages_TeamSeasons_team_season_id",
                        column: x => x.team_season_id,
                        principalTable: "TeamSeasons",
                        principalColumn: "ts_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_team_season_id",
                table: "ChatMessages",
                column: "team_season_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChatMessages");
        }
    }
}
