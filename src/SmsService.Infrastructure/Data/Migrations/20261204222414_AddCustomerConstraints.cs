using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmsService.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1
                    FROM [Customers] WITH (TABLOCKX, HOLDLOCK)
                    WHERE DATALENGTH([CreditNumber]) > 128
                        OR DATALENGTH([Name]) > 400
                        OR DATALENGTH(CONVERT(varchar(max), [PhoneNumber])) > 16
                        OR CONVERT(nvarchar(max), CONVERT(varchar(max), [PhoneNumber])) COLLATE Latin1_General_100_BIN2
                            <> [PhoneNumber] COLLATE Latin1_General_100_BIN2
                )
                    THROW 50001, 'Customer text values do not fit the new column types.', 1;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Customers",
                type: "varchar(16)",
                unicode: false,
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Customers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CreditNumber",
                table: "Customers",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CreditNumber",
                table: "Customers",
                column: "CreditNumber",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Customers_Amount_NonNegative",
                table: "Customers",
                sql: "[Amount] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Customers_DueDate_Valid",
                table: "Customers",
                sql: "[DueDate] > DATEFROMPARTS(1, 1, 1)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Customers_CreditNumber",
                table: "Customers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Customers_Amount_NonNegative",
                table: "Customers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Customers_DueDate_Valid",
                table: "Customers");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(16)",
                oldUnicode: false,
                oldMaxLength: 16);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "CreditNumber",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);
        }
    }
}
