using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identity_Email_Case.Migrations
{
    /// <inheritdoc />
    public partial class mig2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DraftReceiverEmail",
                table: "Messages",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DraftUpdatedDate",
                table: "Messages",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DraftReceiverEmail",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "DraftUpdatedDate",
                table: "Messages");
        }
    }
}
