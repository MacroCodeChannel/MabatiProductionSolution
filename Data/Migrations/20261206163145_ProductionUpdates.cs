using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MabatiProductionSolution.Data.Migrations
{
    /// <inheritdoc />
    public partial class ProductionUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Productions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CoilId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    SheetsProduced = table.Column<int>(type: "int", nullable: false),
                    ConsumedWeightKg = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WasteWeightKg = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WastageReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Productions_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Productions_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Productions_Coils_CoilId",
                        column: x => x.CoilId,
                        principalTable: "Coils",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Productions_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CoilMovements",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CoilId = table.Column<int>(type: "int", nullable: false),
                    ProductionId = table.Column<int>(type: "int", nullable: false),
                    ProductionId1 = table.Column<long>(type: "bigint", nullable: false),
                    WeightKg = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoilMovements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CoilMovements_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoilMovements_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoilMovements_Coils_CoilId",
                        column: x => x.CoilId,
                        principalTable: "Coils",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoilMovements_Productions_ProductionId1",
                        column: x => x.ProductionId1,
                        principalTable: "Productions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CoilMovements_CoilId",
                table: "CoilMovements",
                column: "CoilId");

            migrationBuilder.CreateIndex(
                name: "IX_CoilMovements_CreatedById",
                table: "CoilMovements",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CoilMovements_ModifiedById",
                table: "CoilMovements",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_CoilMovements_ProductionId1",
                table: "CoilMovements",
                column: "ProductionId1");

            migrationBuilder.CreateIndex(
                name: "IX_Productions_CoilId",
                table: "Productions",
                column: "CoilId");

            migrationBuilder.CreateIndex(
                name: "IX_Productions_CreatedById",
                table: "Productions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Productions_ModifiedById",
                table: "Productions",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Productions_OrderId",
                table: "Productions",
                column: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CoilMovements");

            migrationBuilder.DropTable(
                name: "Productions");
        }
    }
}
