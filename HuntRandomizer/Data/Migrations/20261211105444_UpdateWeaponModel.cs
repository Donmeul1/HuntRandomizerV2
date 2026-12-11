using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HuntRandomizer.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWeaponModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "CycleTime",
                table: "Weapons",
                type: "float",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AddColumn<bool>(
                name: "CanDualwield",
                table: "Weapons",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsScarce",
                table: "Weapons",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Tools_Name",
                table: "Tools",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Consumables_Name",
                table: "Consumables",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tools_Name",
                table: "Tools");

            migrationBuilder.DropIndex(
                name: "IX_Consumables_Name",
                table: "Consumables");

            migrationBuilder.DropColumn(
                name: "CanDualwield",
                table: "Weapons");

            migrationBuilder.DropColumn(
                name: "IsScarce",
                table: "Weapons");

            migrationBuilder.AlterColumn<float>(
                name: "CycleTime",
                table: "Weapons",
                type: "real",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");
        }
    }
}
