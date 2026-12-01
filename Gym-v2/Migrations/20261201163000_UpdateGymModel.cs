using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gym_v2.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGymModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "HireDate",
                table: "Trainers",
                type: "varchar(48)",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(string),
                oldType: "varchar",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedAt",
                table: "Members",
                type: "varchar(48)",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(string),
                oldType: "varchar",
                oldDefaultValueSql: "GETDATE()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "HireDate",
                table: "Trainers",
                type: "varchar",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(string),
                oldType: "varchar(48)",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedAt",
                table: "Members",
                type: "varchar",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(string),
                oldType: "varchar(48)",
                oldDefaultValueSql: "GETDATE()");
        }
    }
}
