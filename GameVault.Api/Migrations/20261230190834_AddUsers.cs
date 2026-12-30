using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameVault.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM LibraryEntries;");
            
            migrationBuilder.DropIndex(
                name: "IX_LibraryEntries_GameId_PlatformId",
                table: "LibraryEntries");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "LibraryEntries",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LibraryEntries_GameId",
                table: "LibraryEntries",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_LibraryEntries_UserId_GameId_PlatformId",
                table: "LibraryEntries",
                columns: new[] { "UserId", "GameId", "PlatformId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_LibraryEntries_Users_UserId",
                table: "LibraryEntries",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LibraryEntries_Users_UserId",
                table: "LibraryEntries");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_LibraryEntries_GameId",
                table: "LibraryEntries");

            migrationBuilder.DropIndex(
                name: "IX_LibraryEntries_UserId_GameId_PlatformId",
                table: "LibraryEntries");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "LibraryEntries");

            migrationBuilder.CreateIndex(
                name: "IX_LibraryEntries_GameId_PlatformId",
                table: "LibraryEntries",
                columns: new[] { "GameId", "PlatformId" },
                unique: true);
        }
    }
}
