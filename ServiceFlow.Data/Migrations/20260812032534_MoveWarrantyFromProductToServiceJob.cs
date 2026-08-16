using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceFlow.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoveWarrantyFromProductToServiceJob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WarrantyExpirationDate",
                table: "Products");

            migrationBuilder.AddColumn<DateTime>(
                name: "WarrantyExpirationDate",
                table: "ServiceJobs",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WarrantyExpirationDate",
                table: "ServiceJobs");

            migrationBuilder.AddColumn<DateTime>(
                name: "WarrantyExpirationDate",
                table: "Products",
                type: "datetime2",
                nullable: true);
        }
    }
}
