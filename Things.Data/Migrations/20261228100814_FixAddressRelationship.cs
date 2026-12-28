using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Things.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixAddressRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Address_Customer_CustomerId",
                table: "Address");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerOrder_Address_AddressId",
                table: "CustomerOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerOrder_Address_DeliveryAddressId",
                table: "CustomerOrder");

            migrationBuilder.DropIndex(
                name: "IX_CustomerOrder_AddressId",
                table: "CustomerOrder");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Address",
                table: "Address");

            migrationBuilder.DropColumn(
                name: "AddressId",
                table: "CustomerOrder");

            migrationBuilder.RenameTable(
                name: "Address",
                newName: "CustomerAddress");

            migrationBuilder.RenameColumn(
                name: "Floor",
                table: "CustomerAddress",
                newName: "FloorNo");

            migrationBuilder.RenameIndex(
                name: "IX_Address_CustomerId",
                table: "CustomerAddress",
                newName: "IX_CustomerAddress_CustomerId");

            migrationBuilder.AlterColumn<string>(
                name: "BuildingNo",
                table: "CustomerAddress",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "FloorNo",
                table: "CustomerAddress",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomerAddress",
                table: "CustomerAddress",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerAddress_Customer_CustomerId",
                table: "CustomerAddress",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerOrder_CustomerAddress_DeliveryAddressId",
                table: "CustomerOrder",
                column: "DeliveryAddressId",
                principalTable: "CustomerAddress",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerAddress_Customer_CustomerId",
                table: "CustomerAddress");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerOrder_CustomerAddress_DeliveryAddressId",
                table: "CustomerOrder");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CustomerAddress",
                table: "CustomerAddress");

            migrationBuilder.RenameTable(
                name: "CustomerAddress",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "FloorNo",
                table: "Address",
                newName: "Floor");

            migrationBuilder.RenameIndex(
                name: "IX_CustomerAddress_CustomerId",
                table: "Address",
                newName: "IX_Address_CustomerId");

            migrationBuilder.AddColumn<int>(
                name: "AddressId",
                table: "CustomerOrder",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BuildingNo",
                table: "Address",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "Floor",
                table: "Address",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Address",
                table: "Address",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerOrder_AddressId",
                table: "CustomerOrder",
                column: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_Address_Customer_CustomerId",
                table: "Address",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerOrder_Address_AddressId",
                table: "CustomerOrder",
                column: "AddressId",
                principalTable: "Address",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerOrder_Address_DeliveryAddressId",
                table: "CustomerOrder",
                column: "DeliveryAddressId",
                principalTable: "Address",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
