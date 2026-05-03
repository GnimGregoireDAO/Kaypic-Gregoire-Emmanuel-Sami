using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KayPic.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Matches",
                columns: table => new
                {
                    match_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    home_team_id = table.Column<int>(type: "int", nullable: false),
                    away_team_id = table.Column<int>(type: "int", nullable: false),
                    match_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    home_score = table.Column<int>(type: "int", nullable: true),
                    away_score = table.Column<int>(type: "int", nullable: true),
                    status = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matches", x => x.match_id);
                    table.ForeignKey(
                        name: "FK_Matches_TeamSeasons_away_team_id",
                        column: x => x.away_team_id,
                        principalTable: "TeamSeasons",
                        principalColumn: "ts_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matches_TeamSeasons_home_team_id",
                        column: x => x.home_team_id,
                        principalTable: "TeamSeasons",
                        principalColumn: "ts_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Matches_away_team_id",
                table: "Matches",
                column: "away_team_id");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_home_team_id",
                table: "Matches",
                column: "home_team_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Matches");
        }
    }
}
