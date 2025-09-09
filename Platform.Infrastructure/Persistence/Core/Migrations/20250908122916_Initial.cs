using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Platform.Infrastructure.Persistence.Core.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "core");

            migrationBuilder.CreateTable(
                name: "AssetClass",
                schema: "core",
                columns: table => new
                {
                    AssetClassId = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExternalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "RowVersion", rowVersion: true, nullable: false),
                    DateCreated = table.Column<DateTimeOffset>(type: "datetimeoffset(2)", precision: 2, nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    CreatedBy = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false, defaultValueSql: "SUSER_SNAME()"),
                    DateUpdated = table.Column<DateTimeOffset>(type: "datetimeoffset(2)", precision: 2, nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    UpdatedBy = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false, defaultValueSql: "SUSER_SNAME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetClass", x => x.AssetClassId);
                });

            migrationBuilder.CreateTable(
                name: "AssetGroup",
                schema: "core",
                columns: table => new
                {
                    AssetGroupId = table.Column<byte>(type: "tinyint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExternalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "RowVersion", rowVersion: true, nullable: false),
                    DateCreated = table.Column<DateTimeOffset>(type: "datetimeoffset(2)", precision: 2, nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    CreatedBy = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false, defaultValueSql: "SUSER_SNAME()"),
                    DateUpdated = table.Column<DateTimeOffset>(type: "datetimeoffset(2)", precision: 2, nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    UpdatedBy = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false, defaultValueSql: "SUSER_SNAME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetGroup", x => x.AssetGroupId);
                });

            migrationBuilder.CreateTable(
                name: "AssetSector",
                schema: "core",
                columns: table => new
                {
                    AssetSectorId = table.Column<byte>(type: "tinyint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "RowVersion", rowVersion: true, nullable: false),
                    DateCreated = table.Column<DateTimeOffset>(type: "datetimeoffset(2)", precision: 2, nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    CreatedBy = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false, defaultValueSql: "SUSER_SNAME()"),
                    DateUpdated = table.Column<DateTimeOffset>(type: "datetimeoffset(2)", precision: 2, nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    UpdatedBy = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false, defaultValueSql: "SUSER_SNAME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetSector", x => x.AssetSectorId);
                });

            migrationBuilder.CreateTable(
                name: "Inbox",
                schema: "core",
                columns: table => new
                {
                    OperationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppliedAt = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inbox", x => x.OperationId);
                });

            migrationBuilder.CreateTable(
                name: "Reservation",
                schema: "core",
                columns: table => new
                {
                    OperationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayloadJson = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    HashOfIntent = table.Column<byte[]>(type: "VARBINARY(32)", unicode: false, nullable: false),
                    ReservedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    ExpiresAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservation", x => x.OperationId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetClass_ExternalId",
                schema: "core",
                table: "AssetClass",
                column: "ExternalId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetClass_Name",
                schema: "core",
                table: "AssetClass",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssetClass_Slug",
                schema: "core",
                table: "AssetClass",
                column: "Slug");

            migrationBuilder.CreateIndex(
                name: "IX_AssetGroup_ExternalId",
                schema: "core",
                table: "AssetGroup",
                column: "ExternalId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetGroup_Name",
                schema: "core",
                table: "AssetGroup",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssetGroup_Slug",
                schema: "core",
                table: "AssetGroup",
                column: "Slug");

            migrationBuilder.CreateIndex(
                name: "IX_AssetSector_Name",
                schema: "core",
                table: "AssetSector",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservation_ExpiresAtUtc",
                schema: "core",
                table: "Reservation",
                column: "ExpiresAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetClass",
                schema: "core");

            migrationBuilder.DropTable(
                name: "AssetGroup",
                schema: "core");

            migrationBuilder.DropTable(
                name: "AssetSector",
                schema: "core");

            migrationBuilder.DropTable(
                name: "Inbox",
                schema: "core");

            migrationBuilder.DropTable(
                name: "Reservation",
                schema: "core");
        }
    }
}
