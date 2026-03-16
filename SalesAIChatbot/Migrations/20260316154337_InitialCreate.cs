using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesAIChatbot.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    SellerP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemS = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemDetails = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SellerPrice = table.Column<float>(type: "real", nullable: false),
                    AvailableQuantity = table.Column<int>(type: "int", nullable: false),
                    KickProductPrice = table.Column<float>(type: "real", nullable: false),
                    MPPrecent = table.Column<float>(type: "real", nullable: false),
                    MPExtraPrecent = table.Column<float>(type: "real", nullable: false),
                    MinSellerPrice = table.Column<float>(type: "real", nullable: false),
                    LiveSellerPrice = table.Column<float>(type: "real", nullable: false),
                    CurrencyCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompetitorPriceDiff = table.Column<float>(type: "real", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LiveQuantity = table.Column<int>(type: "int", nullable: false),
                    MarketPlaceName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HandlingTime = table.Column<int>(type: "int", nullable: false),
                    ItemCondition = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesRecords", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalesRecords");
        }
    }
}
