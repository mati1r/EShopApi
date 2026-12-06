using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiTemplate.Migrations
{
    /// <inheritdoc />
    public partial class PaymentOperationHistoryLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PaymentOperations_HistoryId",
                table: "PaymentOperations",
                column: "HistoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentOperations_History_HistoryId",
                table: "PaymentOperations",
                column: "HistoryId",
                principalTable: "History",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentOperations_History_HistoryId",
                table: "PaymentOperations");

            migrationBuilder.DropIndex(
                name: "IX_PaymentOperations_HistoryId",
                table: "PaymentOperations");
        }
    }
}
