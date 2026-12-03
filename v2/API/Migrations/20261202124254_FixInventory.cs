using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class FixInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Inventories_InventoryItemID_InventoryLocationID",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Inventories_InventoryItemID_InventoryLocationID",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_InventoryItemID_InventoryLocationID",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Items_InventoryItemID_InventoryLocationID",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "InventoryItemID",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "InventoryLocationID",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "InventoryItemID",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "InventoryLocationID",
                table: "Items");

            migrationBuilder.CreateIndex(
                name: "IX_Inventories_LocationID",
                table: "Inventories",
                column: "LocationID");

            migrationBuilder.AddForeignKey(
                name: "FK_Inventories_Items_ItemID",
                table: "Inventories",
                column: "ItemID",
                principalTable: "Items",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Inventories_Locations_LocationID",
                table: "Inventories",
                column: "LocationID",
                principalTable: "Locations",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inventories_Items_ItemID",
                table: "Inventories");

            migrationBuilder.DropForeignKey(
                name: "FK_Inventories_Locations_LocationID",
                table: "Inventories");

            migrationBuilder.DropIndex(
                name: "IX_Inventories_LocationID",
                table: "Inventories");

            migrationBuilder.AddColumn<int>(
                name: "InventoryItemID",
                table: "Locations",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InventoryLocationID",
                table: "Locations",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InventoryItemID",
                table: "Items",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InventoryLocationID",
                table: "Items",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Locations_InventoryItemID_InventoryLocationID",
                table: "Locations",
                columns: new[] { "InventoryItemID", "InventoryLocationID" });

            migrationBuilder.CreateIndex(
                name: "IX_Items_InventoryItemID_InventoryLocationID",
                table: "Items",
                columns: new[] { "InventoryItemID", "InventoryLocationID" });

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Inventories_InventoryItemID_InventoryLocationID",
                table: "Items",
                columns: new[] { "InventoryItemID", "InventoryLocationID" },
                principalTable: "Inventories",
                principalColumns: new[] { "ItemID", "LocationID" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Inventories_InventoryItemID_InventoryLocationID",
                table: "Locations",
                columns: new[] { "InventoryItemID", "InventoryLocationID" },
                principalTable: "Inventories",
                principalColumns: new[] { "ItemID", "LocationID" },
                onDelete: ReferentialAction.Cascade);
        }
    }
}
