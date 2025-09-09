using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Platform.Infrastructure.Persistence.Legacy.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dt");

            migrationBuilder.CreateTable(
                name: "AssetClass",
                schema: "dt",
                columns: table => new
                {
                    AssetClassId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExternalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssetClassName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetClass", x => x.AssetClassId);
                });

            migrationBuilder.CreateTable(
                name: "AssetType",
                schema: "dt",
                columns: table => new
                {
                    AssetTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExternalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetType", x => x.AssetTypeId);
                });

            migrationBuilder.CreateTable(
                name: "LegacyOutbox",
                schema: "dt",
                columns: table => new
                {
                    LegacyOutboxId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OperationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JsonPayload = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    HashOfIntent = table.Column<byte[]>(type: "VARBINARY(32)", unicode: false, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    AttemptCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    VisibilityUtc = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    ErrorMessage = table.Column<string>(type: "varchar(8000)", unicode: false, maxLength: 8000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LegacyOutbox", x => x.LegacyOutboxId);
                });

            migrationBuilder.CreateTable(
                name: "SectorType",
                schema: "dt",
                columns: table => new
                {
                    SectorTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectorType", x => x.SectorTypeId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetClass_ExternalId",
                schema: "dt",
                table: "AssetClass",
                column: "ExternalId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetType_ExternalId",
                schema: "dt",
                table: "AssetType",
                column: "ExternalId");

            migrationBuilder.CreateIndex(
                name: "IX_LegacyOutbox_OperationId",
                schema: "dt",
                table: "LegacyOutbox",
                column: "OperationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LegacyOutbox_Status_VisibilityUtc_LegacyOutboxId",
                schema: "dt",
                table: "LegacyOutbox",
                columns: new[] { "Status", "VisibilityUtc", "LegacyOutboxId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetClass",
                schema: "dt");

            migrationBuilder.DropTable(
                name: "AssetType",
                schema: "dt");

            migrationBuilder.DropTable(
                name: "LegacyOutbox",
                schema: "dt");

            migrationBuilder.DropTable(
                name: "SectorType",
                schema: "dt");
        }
    }
}
