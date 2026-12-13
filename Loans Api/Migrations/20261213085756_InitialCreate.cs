using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loans_Api.Migrations;

/// <inheritdoc />
public partial class _20261213085756_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                CreditNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customers", x => x.CreditNumber);
            });

        migrationBuilder.CreateTable(
            name: "Templates",
            columns: table => new
            {
                Type = table.Column<int>(type: "int", nullable: false),
                TemplateText = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Templates", x => x.Type);
            });

        migrationBuilder.CreateTable(
            name: "Loans",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CreditNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                ClosedTimeUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Loans", x => x.Id);
                table.ForeignKey(
                    name: "FK_Loans_Customers_CreditNumber",
                    column: x => x.CreditNumber,
                    principalTable: "Customers",
                    principalColumn: "CreditNumber",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "MessageBirdResponses",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CreditNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Provider = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ProviderMessageId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                StatusDatetimeUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MessageBirdResponses", x => x.Id);
                table.ForeignKey(
                    name: "FK_MessageBirdResponses_Customers_CreditNumber",
                    column: x => x.CreditNumber,
                    principalTable: "Customers",
                    principalColumn: "CreditNumber",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Notifications",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CreditNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                SentDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notifications", x => x.Id);
                table.ForeignKey(
                    name: "FK_Notifications_Customers_CreditNumber",
                    column: x => x.CreditNumber,
                    principalTable: "Customers",
                    principalColumn: "CreditNumber",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Notifications_Templates_Type",
                    column: x => x.Type,
                    principalTable: "Templates",
                    principalColumn: "Type",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Loans_CreditNumber",
            table: "Loans",
            column: "CreditNumber");

        migrationBuilder.CreateIndex(
            name: "IX_MessageBirdResponses_CreditNumber",
            table: "MessageBirdResponses",
            column: "CreditNumber");

        migrationBuilder.CreateIndex(
            name: "IX_Notifications_CreditNumber",
            table: "Notifications",
            column: "CreditNumber");

        migrationBuilder.CreateIndex(
            name: "IX_Notifications_Type",
            table: "Notifications",
            column: "Type");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Loans");

        migrationBuilder.DropTable(
            name: "MessageBirdResponses");

        migrationBuilder.DropTable(
            name: "Notifications");

        migrationBuilder.DropTable(
            name: "Customers");

        migrationBuilder.DropTable(
            name: "Templates");
    }
}
