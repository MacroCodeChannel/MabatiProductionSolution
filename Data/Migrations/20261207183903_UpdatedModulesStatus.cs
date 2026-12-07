using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MabatiProductionSolution.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedModulesStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Vendors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Vehicles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "SaleAgents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Productions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Invoices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Deliveries",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Customers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Coils",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Vendors_StatusId",
                table: "Vendors",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_StatusId",
                table: "Vehicles",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleAgents_StatusId",
                table: "SaleAgents",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Productions_StatusId",
                table: "Productions",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_StatusId",
                table: "Payments",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_StatusId",
                table: "Orders",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_StatusId",
                table: "Invoices",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Deliveries_StatusId",
                table: "Deliveries",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_StatusId",
                table: "Customers",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Coils_StatusId",
                table: "Coils",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Coils_SystemCodeDetails_StatusId",
                table: "Coils",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_SystemCodeDetails_StatusId",
                table: "Customers",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Deliveries_SystemCodeDetails_StatusId",
                table: "Deliveries",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_SystemCodeDetails_StatusId",
                table: "Invoices",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_SystemCodeDetails_StatusId",
                table: "Orders",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_SystemCodeDetails_StatusId",
                table: "Payments",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Productions_SystemCodeDetails_StatusId",
                table: "Productions",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SaleAgents_SystemCodeDetails_StatusId",
                table: "SaleAgents",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_SystemCodeDetails_StatusId",
                table: "Vehicles",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vendors_SystemCodeDetails_StatusId",
                table: "Vendors",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Coils_SystemCodeDetails_StatusId",
                table: "Coils");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_SystemCodeDetails_StatusId",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Deliveries_SystemCodeDetails_StatusId",
                table: "Deliveries");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_SystemCodeDetails_StatusId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_SystemCodeDetails_StatusId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_SystemCodeDetails_StatusId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Productions_SystemCodeDetails_StatusId",
                table: "Productions");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleAgents_SystemCodeDetails_StatusId",
                table: "SaleAgents");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_SystemCodeDetails_StatusId",
                table: "Vehicles");

            migrationBuilder.DropForeignKey(
                name: "FK_Vendors_SystemCodeDetails_StatusId",
                table: "Vendors");

            migrationBuilder.DropIndex(
                name: "IX_Vendors_StatusId",
                table: "Vendors");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_StatusId",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_SaleAgents_StatusId",
                table: "SaleAgents");

            migrationBuilder.DropIndex(
                name: "IX_Productions_StatusId",
                table: "Productions");

            migrationBuilder.DropIndex(
                name: "IX_Payments_StatusId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Orders_StatusId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_StatusId",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Deliveries_StatusId",
                table: "Deliveries");

            migrationBuilder.DropIndex(
                name: "IX_Customers_StatusId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Coils_StatusId",
                table: "Coils");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Vendors");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "SaleAgents");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Productions");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Deliveries");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Coils");
        }
    }
}
