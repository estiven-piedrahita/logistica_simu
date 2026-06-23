using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logistics.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRouteRecalculationMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LastIncidentId",
                table: "Routes",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastRecalculatedAt",
                table: "Routes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_RouteId",
                table: "Shipments",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_VehicleId",
                table: "Shipments",
                column: "VehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Routes_RouteId",
                table: "Shipments",
                column: "RouteId",
                principalTable: "Routes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Shipments_Vehicles_VehicleId",
                table: "Shipments",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Routes_RouteId",
                table: "Shipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Shipments_Vehicles_VehicleId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_RouteId",
                table: "Shipments");

            migrationBuilder.DropIndex(
                name: "IX_Shipments_VehicleId",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "LastIncidentId",
                table: "Routes");

            migrationBuilder.DropColumn(
                name: "LastRecalculatedAt",
                table: "Routes");
        }
    }
}
