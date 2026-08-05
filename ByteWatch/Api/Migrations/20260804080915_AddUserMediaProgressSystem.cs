using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class AddUserMediaProgressSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserMediaEpisodes_Episodes_EpisodeId",
                table: "UserMediaEpisodes");

            migrationBuilder.DropForeignKey(
                name: "FK_UserMediaEpisodes_UserMedia_UserMediaId",
                table: "UserMediaEpisodes");

            migrationBuilder.DropColumn(
                name: "Progress",
                table: "UserMedia");

            migrationBuilder.RenameColumn(
                name: "Watched",
                table: "UserMediaEpisodes",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "UserMediaId",
                table: "UserMediaEpisodes",
                newName: "ProgressId");

            migrationBuilder.RenameIndex(
                name: "IX_UserMediaEpisodes_UserMediaId",
                table: "UserMediaEpisodes",
                newName: "IX_UserMediaEpisodes_ProgressId");

            migrationBuilder.AlterColumn<string>(
                name: "EpisodeId",
                table: "UserMediaEpisodes",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.CreateTable(
                name: "UserMediaProgressEntity",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserMediaId = table.Column<string>(type: "TEXT", nullable: false),
                    WatchedSeconds = table.Column<double>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserMediaProgressEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserMediaProgressEntity_UserMedia_UserMediaId",
                        column: x => x.UserMediaId,
                        principalTable: "UserMedia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserMediaChapterEntity",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    ChapterId = table.Column<string>(type: "TEXT", nullable: false),
                    ProgressId = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    CurrentPage = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserMediaChapterEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserMediaChapterEntity_Chapters_ChapterId",
                        column: x => x.ChapterId,
                        principalTable: "Chapters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserMediaChapterEntity_UserMediaProgressEntity_ProgressId",
                        column: x => x.ProgressId,
                        principalTable: "UserMediaProgressEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserMediaChapterEntity_ChapterId",
                table: "UserMediaChapterEntity",
                column: "ChapterId");

            migrationBuilder.CreateIndex(
                name: "IX_UserMediaChapterEntity_ProgressId",
                table: "UserMediaChapterEntity",
                column: "ProgressId");

            migrationBuilder.CreateIndex(
                name: "IX_UserMediaProgressEntity_UserMediaId",
                table: "UserMediaProgressEntity",
                column: "UserMediaId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserMediaEpisodes_Episodes_EpisodeId",
                table: "UserMediaEpisodes",
                column: "EpisodeId",
                principalTable: "Episodes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserMediaEpisodes_UserMediaProgressEntity_ProgressId",
                table: "UserMediaEpisodes",
                column: "ProgressId",
                principalTable: "UserMediaProgressEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserMediaEpisodes_Episodes_EpisodeId",
                table: "UserMediaEpisodes");

            migrationBuilder.DropForeignKey(
                name: "FK_UserMediaEpisodes_UserMediaProgressEntity_ProgressId",
                table: "UserMediaEpisodes");

            migrationBuilder.DropTable(
                name: "UserMediaChapterEntity");

            migrationBuilder.DropTable(
                name: "UserMediaProgressEntity");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "UserMediaEpisodes",
                newName: "Watched");

            migrationBuilder.RenameColumn(
                name: "ProgressId",
                table: "UserMediaEpisodes",
                newName: "UserMediaId");

            migrationBuilder.RenameIndex(
                name: "IX_UserMediaEpisodes_ProgressId",
                table: "UserMediaEpisodes",
                newName: "IX_UserMediaEpisodes_UserMediaId");

            migrationBuilder.AlterColumn<string>(
                name: "EpisodeId",
                table: "UserMediaEpisodes",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Progress",
                table: "UserMedia",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddForeignKey(
                name: "FK_UserMediaEpisodes_Episodes_EpisodeId",
                table: "UserMediaEpisodes",
                column: "EpisodeId",
                principalTable: "Episodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserMediaEpisodes_UserMedia_UserMediaId",
                table: "UserMediaEpisodes",
                column: "UserMediaId",
                principalTable: "UserMedia",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
