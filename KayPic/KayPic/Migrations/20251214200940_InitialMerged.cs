using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KayPic.Migrations
{
    /// <inheritdoc />
    public partial class InitialMerged : Migration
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
                name: "Location",
                columns: table => new
                {
                    LocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Latitude = table.Column<double>(type: "float", nullable: true),
                    Longitude = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Location", x => x.LocationId);
                });

            migrationBuilder.CreateTable(
                name: "TeamSeasons",
                columns: table => new
                {
                    ts_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ts_status = table.Column<int>(type: "int", nullable: false),
                    ts_chat_key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ts_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamSeasons", x => x.ts_id);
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
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<int>(type: "int", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Province = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyContactName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyContactPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreferredLanguage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Location_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Location",
                        principalColumn: "LocationId");
                });

            migrationBuilder.CreateTable(
                name: "MessagingPersonas",
                columns: table => new
                {
                    mp_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    mp_team_season_id = table.Column<int>(type: "int", nullable: false),
                    mp_status = table.Column<int>(type: "int", nullable: false),
                    mp_category = table.Column<int>(type: "int", nullable: false),
                    mp_fname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    mp_lname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    mp_email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagingPersonas", x => x.mp_id);
                    table.ForeignKey(
                        name: "FK_MessagingPersonas_TeamSeasons_mp_team_season_id",
                        column: x => x.mp_team_season_id,
                        principalTable: "TeamSeasons",
                        principalColumn: "ts_id",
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
                name: "Parents",
                columns: table => new
                {
                    parent_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonaId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    parent_fname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    parent_lname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    parent_email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parents", x => x.parent_id);
                    table.ForeignKey(
                        name: "FK_Parents_AspNetUsers_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    player_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonaId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    player_fname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    player_lname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    player_email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    player_guardian_fname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    player_guardian_lname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    player_guardian_email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.player_id);
                    table.ForeignKey(
                        name: "FK_Players_AspNetUsers_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TeamManagers",
                columns: table => new
                {
                    tm_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonaId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    tm_fname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tm_lname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tm_email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamManagers", x => x.tm_id);
                    table.ForeignKey(
                        name: "FK_TeamManagers_AspNetUsers_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MessagingChats",
                columns: table => new
                {
                    mc_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    mc_team_season_id = table.Column<int>(type: "int", nullable: false),
                    mc_status = table.Column<int>(type: "int", nullable: false),
                    mc_title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_by_mp_id = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagingChats", x => x.mc_id);
                    table.ForeignKey(
                        name: "FK_MessagingChats_MessagingPersonas_created_by_mp_id",
                        column: x => x.created_by_mp_id,
                        principalTable: "MessagingPersonas",
                        principalColumn: "mp_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingChats_TeamSeasons_mc_team_season_id",
                        column: x => x.mc_team_season_id,
                        principalTable: "TeamSeasons",
                        principalColumn: "ts_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "News",
                columns: table => new
                {
                    news_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    news_ts_id = table.Column<int>(type: "int", nullable: false),
                    news_status = table.Column<int>(type: "int", nullable: false),
                    news_title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    news_body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    news_media_category = table.Column<string>(type: "nvarchar(1)", nullable: false),
                    news_url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    author_mp_id = table.Column<int>(type: "int", nullable: false),
                    date_posted = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_start = table.Column<DateTime>(type: "datetime2", nullable: false),
                    date_end = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_News", x => x.news_id);
                    table.ForeignKey(
                        name: "FK_News_MessagingPersonas_author_mp_id",
                        column: x => x.author_mp_id,
                        principalTable: "MessagingPersonas",
                        principalColumn: "mp_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_News_TeamSeasons_news_ts_id",
                        column: x => x.news_ts_id,
                        principalTable: "TeamSeasons",
                        principalColumn: "ts_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MessagingChatPersonas",
                columns: table => new
                {
                    mcp_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    mcp_mc_id = table.Column<int>(type: "int", nullable: false),
                    mcp_ts_id = table.Column<int>(type: "int", nullable: false),
                    mcp_mp_id = table.Column<int>(type: "int", nullable: false),
                    mcp_status = table.Column<int>(type: "int", nullable: false),
                    added_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    mcp_url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagingChatPersonas", x => x.mcp_id);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonas_MessagingChats_mcp_mc_id",
                        column: x => x.mcp_mc_id,
                        principalTable: "MessagingChats",
                        principalColumn: "mc_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonas_MessagingPersonas_mcp_mp_id",
                        column: x => x.mcp_mp_id,
                        principalTable: "MessagingPersonas",
                        principalColumn: "mp_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonas_TeamSeasons_mcp_ts_id",
                        column: x => x.mcp_ts_id,
                        principalTable: "TeamSeasons",
                        principalColumn: "ts_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MessagingChatPersonaMessages",
                columns: table => new
                {
                    mcpm_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    mcpm_mcp_id = table.Column<int>(type: "int", nullable: false),
                    mcpm_mcpmcp_id = table.Column<int>(type: "int", nullable: false),
                    mcpm_ts_id = table.Column<int>(type: "int", nullable: false),
                    mcpm_tsts_id = table.Column<int>(type: "int", nullable: false),
                    mcpm_message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false),
                    edited_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagingChatPersonaMessages", x => x.mcpm_id);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonaMessages_MessagingChatPersonas_mcpm_mcp_id",
                        column: x => x.mcpm_mcp_id,
                        principalTable: "MessagingChatPersonas",
                        principalColumn: "mcp_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonaMessages_MessagingChatPersonas_mcpm_mcpmcp_id",
                        column: x => x.mcpm_mcpmcp_id,
                        principalTable: "MessagingChatPersonas",
                        principalColumn: "mcp_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonaMessages_TeamSeasons_mcpm_tsts_id",
                        column: x => x.mcpm_tsts_id,
                        principalTable: "TeamSeasons",
                        principalColumn: "ts_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MessagingMedias",
                columns: table => new
                {
                    mm_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    mm_mcp_id = table.Column<int>(type: "int", nullable: false),
                    mm_ts_id = table.Column<int>(type: "int", nullable: false),
                    mm_media_category = table.Column<int>(type: "int", nullable: false),
                    mm_url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_by_mp_id = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagingMedias", x => x.mm_id);
                    table.ForeignKey(
                        name: "FK_MessagingMedias_MessagingChatPersonas_mm_mcp_id",
                        column: x => x.mm_mcp_id,
                        principalTable: "MessagingChatPersonas",
                        principalColumn: "mcp_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingMedias_MessagingPersonas_created_by_mp_id",
                        column: x => x.created_by_mp_id,
                        principalTable: "MessagingPersonas",
                        principalColumn: "mp_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingMedias_TeamSeasons_mm_ts_id",
                        column: x => x.mm_ts_id,
                        principalTable: "TeamSeasons",
                        principalColumn: "ts_id",
                        onDelete: ReferentialAction.Restrict);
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
                name: "IX_AspNetUsers_LocationId",
                table: "AspNetUsers",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonaMessages_mcpm_mcp_id",
                table: "MessagingChatPersonaMessages",
                column: "mcpm_mcp_id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonaMessages_mcpm_mcpmcp_id",
                table: "MessagingChatPersonaMessages",
                column: "mcpm_mcpmcp_id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonaMessages_mcpm_tsts_id",
                table: "MessagingChatPersonaMessages",
                column: "mcpm_tsts_id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonas_mcp_mc_id",
                table: "MessagingChatPersonas",
                column: "mcp_mc_id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonas_mcp_mp_id",
                table: "MessagingChatPersonas",
                column: "mcp_mp_id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonas_mcp_ts_id",
                table: "MessagingChatPersonas",
                column: "mcp_ts_id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChats_created_by_mp_id",
                table: "MessagingChats",
                column: "created_by_mp_id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChats_mc_team_season_id",
                table: "MessagingChats",
                column: "mc_team_season_id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingMedias_created_by_mp_id",
                table: "MessagingMedias",
                column: "created_by_mp_id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingMedias_mm_mcp_id",
                table: "MessagingMedias",
                column: "mm_mcp_id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingMedias_mm_ts_id",
                table: "MessagingMedias",
                column: "mm_ts_id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingPersonas_mp_team_season_id",
                table: "MessagingPersonas",
                column: "mp_team_season_id");

            migrationBuilder.CreateIndex(
                name: "IX_News_author_mp_id",
                table: "News",
                column: "author_mp_id");

            migrationBuilder.CreateIndex(
                name: "IX_News_news_ts_id",
                table: "News",
                column: "news_ts_id");

            migrationBuilder.CreateIndex(
                name: "IX_Parents_PersonaId",
                table: "Parents",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_Players_PersonaId",
                table: "Players",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamManagers_PersonaId",
                table: "TeamManagers",
                column: "PersonaId");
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
                name: "MessagingChatPersonaMessages");

            migrationBuilder.DropTable(
                name: "MessagingMedias");

            migrationBuilder.DropTable(
                name: "News");

            migrationBuilder.DropTable(
                name: "Parents");

            migrationBuilder.DropTable(
                name: "Players");

            migrationBuilder.DropTable(
                name: "TeamManagers");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "MessagingChatPersonas");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "MessagingChats");

            migrationBuilder.DropTable(
                name: "Location");

            migrationBuilder.DropTable(
                name: "MessagingPersonas");

            migrationBuilder.DropTable(
                name: "TeamSeasons");
        }
    }
}
