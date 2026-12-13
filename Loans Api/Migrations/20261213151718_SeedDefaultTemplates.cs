using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loans_Api.Migrations;

/// <inheritdoc />
public partial class _20261213151718_SeedDefaultTemplates : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Templates",
            columns: new[] { "Type", "TemplateText" },
            values: new object[,]
            {
                { 1, "{CreditNumber}\nDear {Name},\n\nplease pay back the amount of {Amount} by {DueDate}.\n\nKind regards,\nVexcash" },
                { 2, "{CreditNumber}\nDear {Name},\n\nthe amount of {Amount} due on {DueDate} has not been received. Please pay the amount immediately.\n\nKind regards,\nVexcash" },
                { 3, "{CreditNumber}\nDear {Name},\n\nas the amount of {Amount} remains unpaid despite our payment notice, we hereby terminate the contract.\n\nKind regards,\nVexcash" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Templates",
            keyColumn: "Type",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Templates",
            keyColumn: "Type",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Templates",
            keyColumn: "Type",
            keyValue: 3);
    }
}
