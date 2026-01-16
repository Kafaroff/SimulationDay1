using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Simulation_Ticket_16.Migrations
{
    /// <inheritdoc />
    public partial class Tablechanged : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Job",
                table: "Trainers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Job",
                table: "Trainers");
        }
    }
}
