using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoOrchestrator.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddAgentOutput : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AgentOutput",
                table: "Items",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "AgentOutputAt",
                table: "Items",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgentOutput",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "AgentOutputAt",
                table: "Items");
        }
    }
}
