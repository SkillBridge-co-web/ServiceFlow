using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceFlow.Data.Migrations
{
    public partial class AddInventoryAndJobItems : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ---------------------------------------------------------
            // 1. Remove old foreign keys first
            // ---------------------------------------------------------

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Customers_CustomerId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceJobs_Products_ProductId",
                table: "ServiceJobs");

            // ---------------------------------------------------------
            // 2. Remove old indexes
            // ---------------------------------------------------------

            migrationBuilder.DropIndex(
                name: "IX_ServiceJobs_ProductId",
                table: "ServiceJobs");

            migrationBuilder.DropIndex(
                name: "IX_Products_CustomerId",
                table: "Products");

            // ---------------------------------------------------------
            // 3. Add the new ServiceJob fields
            // ---------------------------------------------------------

            migrationBuilder.AddColumn<decimal>(
                name: "NetPrice",
                table: "ServiceJobs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "StockDeducted",
                table: "ServiceJobs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            // ---------------------------------------------------------
            // 4. Update Product columns
            // ---------------------------------------------------------

            migrationBuilder.AlterColumn<string>(
                name: "SerialNumber",
                table: "Products",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Products",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            // IMPORTANT:
            // Add StockQuantity as a NEW column.
            // Do NOT rename CustomerId.
            migrationBuilder.AddColumn<int>(
                name: "StockQuantity",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // ---------------------------------------------------------
            // 5. Create JobItems while old ServiceJobs.ProductId
            //    still exists so we can preserve existing job/product
            //    relationships.
            // ---------------------------------------------------------

            migrationBuilder.CreateTable(
                name: "JobItems",
                columns: table => new
                {
                    Id = table.Column<int>(
                        type: "int",
                        nullable: false)
                        .Annotation(
                            "SqlServer:Identity",
                            "1, 1"),

                    ServiceJobId = table.Column<int>(
                        type: "int",
                        nullable: false),

                    ProductId = table.Column<int>(
                        type: "int",
                        nullable: false),

                    Quantity = table.Column<int>(
                        type: "int",
                        nullable: false),

                    CreatedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false),

                    UpdatedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_JobItems",
                        x => x.Id);

                    table.ForeignKey(
                        name: "FK_JobItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id");

                    table.ForeignKey(
                        name: "FK_JobItems_ServiceJobs_ServiceJobId",
                        column: x => x.ServiceJobId,
                        principalTable: "ServiceJobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobItems_ProductId",
                table: "JobItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_JobItems_ServiceJobId",
                table: "JobItems",
                column: "ServiceJobId");

            // ---------------------------------------------------------
            // 6. Preserve existing ServiceJob -> Product relationships
            //
            // Every old job had one ProductId.
            // Convert that to one JobItem with Quantity = 1.
            // ---------------------------------------------------------

            migrationBuilder.Sql(@"
                INSERT INTO JobItems
                    (ServiceJobId, ProductId, Quantity, CreatedAt, UpdatedAt)
                SELECT
                    Id,
                    ProductId,
                    1,
                    GETUTCDATE(),
                    NULL
                FROM ServiceJobs;
            ");

            // ---------------------------------------------------------
            // 7. Now the old ProductId can safely be removed
            // ---------------------------------------------------------

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "ServiceJobs");

            // ---------------------------------------------------------
            // 8. Product no longer belongs to Customer
            // ---------------------------------------------------------

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "Products");

            // InstallationDate is no longer part of inventory Product
            migrationBuilder.DropColumn(
                name: "InstallationDate",
                table: "Products");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // ---------------------------------------------------------
            // Reverse the new structure
            // ---------------------------------------------------------

            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "ServiceJobs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "InstallationDate",
                table: "Products",
                type: "datetime2",
                nullable: true);

            // Copy one product back to ServiceJobs before removing JobItems.
            // This is only a best-effort rollback because a job can now have
            // multiple products, while the old structure allowed only one.

            migrationBuilder.Sql(@"
                UPDATE sj
                SET ProductId =
                (
                    SELECT TOP 1 ji.ProductId
                    FROM JobItems ji
                    WHERE ji.ServiceJobId = sj.Id
                    ORDER BY ji.Id
                )
                FROM ServiceJobs sj
                WHERE EXISTS
                (
                    SELECT 1
                    FROM JobItems ji
                    WHERE ji.ServiceJobId = sj.Id
                );
            ");

            migrationBuilder.DropTable(
                name: "JobItems");

            migrationBuilder.DropColumn(
                name: "NetPrice",
                table: "ServiceJobs");

            migrationBuilder.DropColumn(
                name: "StockDeducted",
                table: "ServiceJobs");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "StockQuantity",
                table: "Products");

            migrationBuilder.AlterColumn<string>(
                name: "SerialNumber",
                table: "Products",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Products",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "Products",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceJobs_ProductId",
                table: "ServiceJobs",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CustomerId",
                table: "Products",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceJobs_Products_ProductId",
                table: "ServiceJobs",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Customers_CustomerId",
                table: "Products",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id");
        }
    }
}