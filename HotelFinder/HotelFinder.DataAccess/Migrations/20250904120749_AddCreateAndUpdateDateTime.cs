using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelFinder.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddCreateAndUpdateDateTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDateTime",
                table: "Hotels",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDateTime",
                table: "Hotels",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateDateTime",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "UpdateDateTime",
                table: "Hotels");
        }
    }
}
