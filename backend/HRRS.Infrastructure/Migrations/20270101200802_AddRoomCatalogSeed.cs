using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HRRS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomCatalogSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReservationRoom_Rooms_RoomId",
                table: "ReservationRoom");

            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_RoomTypes_RoomTypeId",
                table: "Rooms");

            migrationBuilder.DropForeignKey(
                name: "FK_RoomTypeFacilities_Facilities_FacilityId",
                table: "RoomTypeFacilities");

            migrationBuilder.DropForeignKey(
                name: "FK_RoomTypeFacilities_RoomTypes_RoomTypeId",
                table: "RoomTypeFacilities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoomTypes",
                table: "RoomTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoomTypeFacilities",
                table: "RoomTypeFacilities");

            migrationBuilder.DropIndex(
                name: "IX_RoomTypeFacilities_RoomTypeId",
                table: "RoomTypeFacilities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Rooms",
                table: "Rooms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Facilities",
                table: "Facilities");

            migrationBuilder.DropColumn(
                name: "RoomTypeFacilityId",
                table: "RoomTypeFacilities");

            migrationBuilder.RenameTable(
                name: "RoomTypes",
                newName: "RoomType");

            migrationBuilder.RenameTable(
                name: "RoomTypeFacilities",
                newName: "RoomTypeFacility");

            migrationBuilder.RenameTable(
                name: "Rooms",
                newName: "Room");

            migrationBuilder.RenameTable(
                name: "Facilities",
                newName: "Facility");

            migrationBuilder.RenameIndex(
                name: "IX_RoomTypeFacilities_FacilityId",
                table: "RoomTypeFacility",
                newName: "IX_RoomTypeFacility_FacilityId");

            migrationBuilder.RenameIndex(
                name: "IX_Rooms_RoomTypeId",
                table: "Room",
                newName: "IX_Room_RoomTypeId");

            migrationBuilder.AlterColumn<decimal>(
                name: "PricePerNight",
                table: "RoomType",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "RoomType",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "RoomType",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "RoomType",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "RoomNumber",
                table: "Room",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Room",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<int>(
                name: "Floor",
                table: "Room",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OperationalStatus",
                table: "Room",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            
migrationBuilder.RenameColumn(
    name: "Name",
    table: "Facility",
    newName: "FacilityName");

migrationBuilder.AlterColumn<string>(
    name: "FacilityName",
    table: "Facility",
    type: "nvarchar(100)",
    maxLength: 100,
    nullable: false,
    oldClrType: typeof(string),
    oldType: "nvarchar(max)");
migrationBuilder.AddPrimaryKey(
                name: "PK_RoomType",
                table: "RoomType",
                column: "RoomTypeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoomTypeFacility",
                table: "RoomTypeFacility",
                columns: new[] { "RoomTypeId", "FacilityId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Room",
                table: "Room",
                column: "RoomId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Facility",
                table: "Facility",
                column: "FacilityId");

            migrationBuilder.InsertData(
                table: "Facility",
                columns: new[] { "FacilityId", "FacilityName" },
                values: new object[,]
                {
                    { 1, "Wi-Fi" },
                    { 2, "Air Conditioning" },
                    { 3, "Television" },
                    { 4, "Mini Fridge" }
                });

            migrationBuilder.InsertData(
                table: "RoomType",
                columns: new[] { "RoomTypeId", "Capacity", "Description", "IsActive", "Name", "PricePerNight" },
                values: new object[,]
                {
                    { 1, 2, "Standard room for up to two guests.", true, "Standard", 100m },
                    { 2, 3, "Deluxe room for up to three guests.", true, "Deluxe", 150m },
                    { 3, 4, "Suite for up to four guests.", true, "Family Suite", 250m }
                });

            migrationBuilder.InsertData(
                table: "RoomTypeFacility",
                columns: new[] { "FacilityId", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 1 },
                    { 1, 2 },
                    { 2, 2 },
                    { 3, 2 },
                    { 4, 2 },
                    { 1, 3 },
                    { 2, 3 },
                    { 3, 3 },
                    { 4, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoomType_Name",
                table: "RoomType",
                column: "Name",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_RoomType_Capacity",
                table: "RoomType",
                sql: "[Capacity] >= 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RoomType_PricePerNight",
                table: "RoomType",
                sql: "[PricePerNight] > 0");

            migrationBuilder.CreateIndex(
                name: "IX_Room_RoomNumber",
                table: "Room",
                column: "RoomNumber",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Room_OperationalStatus",
                table: "Room",
                sql: "[OperationalStatus] IN ('Ready', 'Occupied', 'Needs Cleaning', 'Under Maintenance')");

            migrationBuilder.CreateIndex(
                name: "IX_Facility_FacilityName",
                table: "Facility",
                column: "FacilityName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReservationRoom_Room_RoomId",
                table: "ReservationRoom",
                column: "RoomId",
                principalTable: "Room",
                principalColumn: "RoomId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Room_RoomType_RoomTypeId",
                table: "Room",
                column: "RoomTypeId",
                principalTable: "RoomType",
                principalColumn: "RoomTypeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomTypeFacility_Facility_FacilityId",
                table: "RoomTypeFacility",
                column: "FacilityId",
                principalTable: "Facility",
                principalColumn: "FacilityId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomTypeFacility_RoomType_RoomTypeId",
                table: "RoomTypeFacility",
                column: "RoomTypeId",
                principalTable: "RoomType",
                principalColumn: "RoomTypeId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReservationRoom_Room_RoomId",
                table: "ReservationRoom");

            migrationBuilder.DropForeignKey(
                name: "FK_Room_RoomType_RoomTypeId",
                table: "Room");

            migrationBuilder.DropForeignKey(
                name: "FK_RoomTypeFacility_Facility_FacilityId",
                table: "RoomTypeFacility");

            migrationBuilder.DropForeignKey(
                name: "FK_RoomTypeFacility_RoomType_RoomTypeId",
                table: "RoomTypeFacility");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoomTypeFacility",
                table: "RoomTypeFacility");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoomType",
                table: "RoomType");

            migrationBuilder.DropIndex(
                name: "IX_RoomType_Name",
                table: "RoomType");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RoomType_Capacity",
                table: "RoomType");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RoomType_PricePerNight",
                table: "RoomType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Room",
                table: "Room");

            migrationBuilder.DropIndex(
                name: "IX_Room_RoomNumber",
                table: "Room");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Room_OperationalStatus",
                table: "Room");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Facility",
                table: "Facility");

            migrationBuilder.DropIndex(
                name: "IX_Facility_FacilityName",
                table: "Facility");

            migrationBuilder.DeleteData(
                table: "RoomTypeFacility",
                keyColumns: new[] { "FacilityId", "RoomTypeId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "RoomTypeFacility",
                keyColumns: new[] { "FacilityId", "RoomTypeId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "RoomTypeFacility",
                keyColumns: new[] { "FacilityId", "RoomTypeId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "RoomTypeFacility",
                keyColumns: new[] { "FacilityId", "RoomTypeId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "RoomTypeFacility",
                keyColumns: new[] { "FacilityId", "RoomTypeId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "RoomTypeFacility",
                keyColumns: new[] { "FacilityId", "RoomTypeId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "RoomTypeFacility",
                keyColumns: new[] { "FacilityId", "RoomTypeId" },
                keyValues: new object[] { 4, 2 });

            migrationBuilder.DeleteData(
                table: "RoomTypeFacility",
                keyColumns: new[] { "FacilityId", "RoomTypeId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "RoomTypeFacility",
                keyColumns: new[] { "FacilityId", "RoomTypeId" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "RoomTypeFacility",
                keyColumns: new[] { "FacilityId", "RoomTypeId" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "RoomTypeFacility",
                keyColumns: new[] { "FacilityId", "RoomTypeId" },
                keyValues: new object[] { 4, 3 });

            migrationBuilder.DeleteData(
                table: "Facility",
                keyColumn: "FacilityId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Facility",
                keyColumn: "FacilityId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Facility",
                keyColumn: "FacilityId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Facility",
                keyColumn: "FacilityId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RoomType",
                keyColumn: "RoomTypeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RoomType",
                keyColumn: "RoomTypeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RoomType",
                keyColumn: "RoomTypeId",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "Floor",
                table: "Room");

            migrationBuilder.DropColumn(
                name: "OperationalStatus",
                table: "Room");

            migrationBuilder.DropColumn(
                name: "FacilityName",
                table: "Facility");

            migrationBuilder.RenameTable(
                name: "RoomTypeFacility",
                newName: "RoomTypeFacilities");

            migrationBuilder.RenameTable(
                name: "RoomType",
                newName: "RoomTypes");

            migrationBuilder.RenameTable(
                name: "Room",
                newName: "Rooms");

            migrationBuilder.RenameTable(
                name: "Facility",
                newName: "Facilities");

            migrationBuilder.RenameIndex(
                name: "IX_RoomTypeFacility_FacilityId",
                table: "RoomTypeFacilities",
                newName: "IX_RoomTypeFacilities_FacilityId");

            migrationBuilder.RenameIndex(
                name: "IX_Room_RoomTypeId",
                table: "Rooms",
                newName: "IX_Rooms_RoomTypeId");

            migrationBuilder.AddColumn<int>(
                name: "RoomTypeFacilityId",
                table: "RoomTypeFacilities",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<decimal>(
                name: "PricePerNight",
                table: "RoomTypes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "RoomTypes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "RoomTypes",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "RoomTypes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "RoomNumber",
                table: "Rooms",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Rooms",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Facilities",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoomTypeFacilities",
                table: "RoomTypeFacilities",
                column: "RoomTypeFacilityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoomTypes",
                table: "RoomTypes",
                column: "RoomTypeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Rooms",
                table: "Rooms",
                column: "RoomId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Facilities",
                table: "Facilities",
                column: "FacilityId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomTypeFacilities_RoomTypeId",
                table: "RoomTypeFacilities",
                column: "RoomTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReservationRoom_Rooms_RoomId",
                table: "ReservationRoom",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "RoomId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_RoomTypes_RoomTypeId",
                table: "Rooms",
                column: "RoomTypeId",
                principalTable: "RoomTypes",
                principalColumn: "RoomTypeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomTypeFacilities_Facilities_FacilityId",
                table: "RoomTypeFacilities",
                column: "FacilityId",
                principalTable: "Facilities",
                principalColumn: "FacilityId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomTypeFacilities_RoomTypes_RoomTypeId",
                table: "RoomTypeFacilities",
                column: "RoomTypeId",
                principalTable: "RoomTypes",
                principalColumn: "RoomTypeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
