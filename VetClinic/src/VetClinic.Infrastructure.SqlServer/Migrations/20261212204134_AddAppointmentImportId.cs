using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetClinic.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class AddAppointmentImportId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "ImportId",
            table: "Appointments",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_ImportId",
            table: "Appointments",
            column: "ImportId",
            unique: true,
            filter: "[ImportId] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Appointments_ImportId",
            table: "Appointments");

        migrationBuilder.DropColumn(
            name: "ImportId",
            table: "Appointments");
    }
}
