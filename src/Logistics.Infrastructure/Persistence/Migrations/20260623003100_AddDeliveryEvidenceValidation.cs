using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logistics.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveryEvidenceValidation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExtractedTrackingNumber",
                table: "DeliveryEvidence",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdentificationNumber",
                table: "DeliveryEvidence",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiverName",
                table: "DeliveryEvidence",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ResponsibleUserId",
                table: "DeliveryEvidence",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ValidatedAt",
                table: "DeliveryEvidence",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ValidationNotes",
                table: "DeliveryEvidence",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ValidationStatus",
                table: "DeliveryEvidence",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExtractedTrackingNumber",
                table: "DeliveryEvidence");

            migrationBuilder.DropColumn(
                name: "IdentificationNumber",
                table: "DeliveryEvidence");

            migrationBuilder.DropColumn(
                name: "ReceiverName",
                table: "DeliveryEvidence");

            migrationBuilder.DropColumn(
                name: "ResponsibleUserId",
                table: "DeliveryEvidence");

            migrationBuilder.DropColumn(
                name: "ValidatedAt",
                table: "DeliveryEvidence");

            migrationBuilder.DropColumn(
                name: "ValidationNotes",
                table: "DeliveryEvidence");

            migrationBuilder.DropColumn(
                name: "ValidationStatus",
                table: "DeliveryEvidence");
        }
    }
}
