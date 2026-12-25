using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymSystemManagement.Migrations
{
    /// <inheritdoc />
    public partial class Fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CheckPhone1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CheckPhone",
                table: "Members");


            migrationBuilder.RenameColumn(
                name: "phone",
                table: "Trainers",
                newName: "Phone");

            migrationBuilder.RenameIndex(
                name: "IX_Trainers_phone",
                table: "Trainers",
                newName: "IX_Trainers_Phone");

            migrationBuilder.RenameColumn(
                name: "phone",
                table: "Members",
                newName: "Phone");

            migrationBuilder.RenameIndex(
                name: "IX_Members_phone",
                table: "Members",
                newName: "IX_Members_Phone");

            migrationBuilder.AddCheckConstraint(
                name: "CheckPhone1",
                table: "Trainers",
                sql: "Len(Phone)=11 And Phone Like '010%' Or Phone Like '011%'  Or Phone Like '012%'  Or Phone Like '015%'");

            migrationBuilder.AddCheckConstraint(
                name: "CheckPhone",
                table: "Members",
                sql: "Len(Phone)=11 And Phone Like '010%' Or Phone Like '011%'  Or Phone Like '012%'  Or Phone Like '015%'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CheckPhone1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CheckPhone",
                table: "Members");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Trainers",
                newName: "phone");

            migrationBuilder.RenameIndex(
                name: "IX_Trainers_Phone",
                table: "Trainers",
                newName: "IX_Trainers_phone");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Members",
                newName: "phone");

            migrationBuilder.RenameIndex(
                name: "IX_Members_Phone",
                table: "Members",
                newName: "IX_Members_phone");


            migrationBuilder.AddCheckConstraint(
                name: "CheckPhone1",
                table: "Trainers",
                sql: "Len(Phone)=11 And Phone Like '010%' Or Phone Like '011'  Or Phone Like '012%'  Or Phone Like '015%'");

            migrationBuilder.AddCheckConstraint(
                name: "CheckPhone",
                table: "Members",
                sql: "Len(Phone)=11 And Phone Like '010%' Or Phone Like '011'  Or Phone Like '012%'  Or Phone Like '015%'");
        }
    }
}
