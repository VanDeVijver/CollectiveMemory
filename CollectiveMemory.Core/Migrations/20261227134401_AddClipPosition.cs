using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollectiveMemory.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddClipPosition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Position",
                table: "Clips",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Existing clips keep the order they had on the website: newest first.
            migrationBuilder.Sql("""
                UPDATE "Clips" SET "Position" = o.rank
                FROM (SELECT "Id", ROW_NUMBER() OVER (ORDER BY "CreatedAt" DESC, "Id") AS rank FROM "Clips") o
                WHERE "Clips"."Id" = o."Id";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Position",
                table: "Clips");
        }
    }
}
