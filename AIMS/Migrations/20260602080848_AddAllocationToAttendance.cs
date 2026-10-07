using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIMS.Migrations
{
    /// <inheritdoc />
    public partial class AddAllocationToAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InstructorAllocationId",
                table: "StudentAttendances",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentAttendances_InstructorAllocationId",
                table: "StudentAttendances",
                column: "InstructorAllocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentAttendances_InstructorAllocations",
                table: "StudentAttendances",
                column: "InstructorAllocationId",
                principalTable: "InstructorAllocations",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentAttendances_InstructorAllocations",
                table: "StudentAttendances");

            migrationBuilder.DropIndex(
                name: "IX_StudentAttendances_InstructorAllocationId",
                table: "StudentAttendances");

            migrationBuilder.DropColumn(
                name: "InstructorAllocationId",
                table: "StudentAttendances");
        }
    }
}
