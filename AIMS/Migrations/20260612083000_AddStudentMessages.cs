using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIMS.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    ActionBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__StudentM__3214EC0799246CAF", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentMessages_ActionBy",
                table: "StudentMessages",
                column: "ActionBy");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMessages_CreatedDate",
                table: "StudentMessages",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMessages_IsActive",
                table: "StudentMessages",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMessages_IsDeleted",
                table: "StudentMessages",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMessages_StudentId",
                table: "StudentMessages",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentMessages");
        }
    }
}
