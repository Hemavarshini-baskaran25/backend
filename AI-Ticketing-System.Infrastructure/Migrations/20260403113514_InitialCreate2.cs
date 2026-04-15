using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AI_Ticketing_System.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Engineers_AssignedEngineerId",
                table: "Tickets");

            migrationBuilder.RenameColumn(
                name: "AssignedEngineerId",
                table: "Tickets",
                newName: "UserId1");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_AssignedEngineerId",
                table: "Tickets",
                newName: "IX_Tickets_UserId1");

            migrationBuilder.AlterColumn<string>(
                name: "Priority",
                table: "Tickets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "AssignedEmployeeId",
                table: "Tickets",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_AssignedEmployeeId",
                table: "Tickets",
                column: "AssignedEmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Engineers_AssignedEmployeeId",
                table: "Tickets",
                column: "AssignedEmployeeId",
                principalTable: "Engineers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Users_UserId1",
                table: "Tickets",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Engineers_AssignedEmployeeId",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Users_UserId1",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_AssignedEmployeeId",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "AssignedEmployeeId",
                table: "Tickets");

            migrationBuilder.RenameColumn(
                name: "UserId1",
                table: "Tickets",
                newName: "AssignedEngineerId");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_UserId1",
                table: "Tickets",
                newName: "IX_Tickets_AssignedEngineerId");

            migrationBuilder.AlterColumn<int>(
                name: "Priority",
                table: "Tickets",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Engineers_AssignedEngineerId",
                table: "Tickets",
                column: "AssignedEngineerId",
                principalTable: "Engineers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
