using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_StaffMembers_StaffId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceStaff_StaffMembers_StaffMembersId",
                table: "ServiceStaff");

            migrationBuilder.DropForeignKey(
                name: "FK_StaffMembers_businesses_BusinessId",
                table: "StaffMembers");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkingHours_StaffMembers_StaffId",
                table: "WorkingHours");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StaffMembers",
                table: "StaffMembers");

            migrationBuilder.RenameTable(
                name: "StaffMembers",
                newName: "staff_members");

            migrationBuilder.RenameIndex(
                name: "IX_StaffMembers_BusinessId",
                table: "staff_members",
                newName: "IX_staff_members_BusinessId");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "staff_members",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "PK_staff_members",
                table: "staff_members",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_staff_members_StaffId",
                table: "Bookings",
                column: "StaffId",
                principalTable: "staff_members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceStaff_staff_members_StaffMembersId",
                table: "ServiceStaff",
                column: "StaffMembersId",
                principalTable: "staff_members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_staff_members_businesses_BusinessId",
                table: "staff_members",
                column: "BusinessId",
                principalTable: "businesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkingHours_staff_members_StaffId",
                table: "WorkingHours",
                column: "StaffId",
                principalTable: "staff_members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_staff_members_StaffId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceStaff_staff_members_StaffMembersId",
                table: "ServiceStaff");

            migrationBuilder.DropForeignKey(
                name: "FK_staff_members_businesses_BusinessId",
                table: "staff_members");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkingHours_staff_members_StaffId",
                table: "WorkingHours");

            migrationBuilder.DropPrimaryKey(
                name: "PK_staff_members",
                table: "staff_members");

            migrationBuilder.RenameTable(
                name: "staff_members",
                newName: "StaffMembers");

            migrationBuilder.RenameIndex(
                name: "IX_staff_members_BusinessId",
                table: "StaffMembers",
                newName: "IX_StaffMembers_BusinessId");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "StaffMembers",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StaffMembers",
                table: "StaffMembers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_StaffMembers_StaffId",
                table: "Bookings",
                column: "StaffId",
                principalTable: "StaffMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceStaff_StaffMembers_StaffMembersId",
                table: "ServiceStaff",
                column: "StaffMembersId",
                principalTable: "StaffMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StaffMembers_businesses_BusinessId",
                table: "StaffMembers",
                column: "BusinessId",
                principalTable: "businesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkingHours_StaffMembers_StaffId",
                table: "WorkingHours",
                column: "StaffId",
                principalTable: "StaffMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
