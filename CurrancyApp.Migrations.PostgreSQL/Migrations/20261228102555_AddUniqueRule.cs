using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CurrancyApp.Migrations.PostgreSQL.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueRule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRates_Code_Date",
                table: "ExchangeRates",
                columns: new[] { "Code", "Date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ExchangeRates_Code_Date",
                table: "ExchangeRates");
        }
    }
}
