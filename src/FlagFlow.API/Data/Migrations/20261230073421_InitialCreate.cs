using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FlagFlow.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Environments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Environments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeatureFlags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureFlags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SdkKeys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnvironmentId = table.Column<int>(type: "int", nullable: false),
                    KeyHash = table.Column<byte[]>(type: "binary(32)", nullable: false),
                    KeyPrefix = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SdkKeys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SdkKeys_Environments_EnvironmentId",
                        column: x => x.EnvironmentId,
                        principalTable: "Environments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeatureFlagConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeatureFlagId = table.Column<int>(type: "int", nullable: false),
                    EnvironmentId = table.Column<int>(type: "int", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    RolloutPercentage = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)0),
                    RolloutType = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)1),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureFlagConfigurations", x => x.Id);
                    table.CheckConstraint("CK_FeatureFlagConfigurations_RolloutPercentage", "[RolloutPercentage] BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_FeatureFlagConfigurations_RolloutType", "[RolloutType] IN (1, 2)");
                    table.ForeignKey(
                        name: "FK_FeatureFlagConfigurations_Environments_EnvironmentId",
                        column: x => x.EnvironmentId,
                        principalTable: "Environments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeatureFlagConfigurations_FeatureFlags_FeatureFlagId",
                        column: x => x.FeatureFlagId,
                        principalTable: "FeatureFlags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeatureFlagTargets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConfigurationId = table.Column<int>(type: "int", nullable: false),
                    TargetType = table.Column<byte>(type: "tinyint", nullable: false),
                    TenantId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureFlagTargets", x => x.Id);
                    table.CheckConstraint("CK_FeatureFlagTargets_TargetType", "(\r\n    [TargetType] = 1\r\n    AND [UserId] IS NULL\r\n)\r\nOR\r\n(\r\n    [TargetType] = 2\r\n    AND [UserId] IS NOT NULL\r\n    AND LEN(LTRIM(RTRIM([UserId]))) > 0\r\n)");
                    table.CheckConstraint("CK_FeatureFlagTargets_TenantId", "LEN(LTRIM(RTRIM([TenantId]))) > 0");
                    table.ForeignKey(
                        name: "FK_FeatureFlagTargets_FeatureFlagConfigurations_ConfigurationId",
                        column: x => x.ConfigurationId,
                        principalTable: "FeatureFlagConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Environments",
                columns: new[] { "Id", "CreatedAtUtc", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Development" },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "QA" },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Production" }
                });

            migrationBuilder.CreateIndex(
                name: "UX_Environments_Name",
                table: "Environments",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeatureFlagConfigurations_EnvironmentId",
                table: "FeatureFlagConfigurations",
                column: "EnvironmentId");

            migrationBuilder.CreateIndex(
                name: "UX_FeatureFlagConfigurations_Flag_Environment",
                table: "FeatureFlagConfigurations",
                columns: new[] { "FeatureFlagId", "EnvironmentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_FeatureFlags_Key",
                table: "FeatureFlags",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_FeatureFlagTargets_Tenant",
                table: "FeatureFlagTargets",
                columns: new[] { "ConfigurationId", "TenantId" },
                unique: true,
                filter: "[TargetType] = 1");

            migrationBuilder.CreateIndex(
                name: "UX_FeatureFlagTargets_User",
                table: "FeatureFlagTargets",
                columns: new[] { "ConfigurationId", "TenantId", "UserId" },
                unique: true,
                filter: "[TargetType] = 2");

            migrationBuilder.CreateIndex(
                name: "IX_SdkKeys_EnvironmentId",
                table: "SdkKeys",
                column: "EnvironmentId");

            migrationBuilder.CreateIndex(
                name: "UX_SdkKeys_KeyHash",
                table: "SdkKeys",
                column: "KeyHash",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeatureFlagTargets");

            migrationBuilder.DropTable(
                name: "SdkKeys");

            migrationBuilder.DropTable(
                name: "FeatureFlagConfigurations");

            migrationBuilder.DropTable(
                name: "Environments");

            migrationBuilder.DropTable(
                name: "FeatureFlags");
        }
    }
}
