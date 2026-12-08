using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetClinic.Infrastructure.SqlServer.Migrations;

/// <inheritdoc />
public partial class AddClinicFieldConstraints : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // DATALENGTH учитывает завершающие пробелы и измеряет размер nvarchar в байтах.
        migrationBuilder.Sql("""
            IF EXISTS (
                SELECT 1 FROM [Breeds] WHERE DATALENGTH([Name]) > 200
                UNION ALL
                SELECT 1 FROM [Specializations] WHERE DATALENGTH([Name]) > 300
                UNION ALL
                SELECT 1 FROM [Pets] WHERE DATALENGTH([Name]) > 200
                UNION ALL
                SELECT 1 FROM [Owners] WHERE DATALENGTH([FullName]) > 300
                    OR DATALENGTH([Phone]) > 64 OR DATALENGTH([Address]) > 500
                UNION ALL
                SELECT 1 FROM [Veterinarians] WHERE DATALENGTH([PassportNumber]) > 40
                    OR DATALENGTH([FullName]) > 300
            )
                THROW 50001, N'Перед обновлением базы исправьте записи, которые превышают новые ограничения длины.', 1;

            IF EXISTS (
                SELECT 1 FROM [Veterinarians] GROUP BY [PassportNumber] HAVING COUNT(*) > 1
            )
                THROW 50002, N'Перед обновлением базы исправьте повторяющиеся номера паспортов ветеринаров.', 1;
            """);

        migrationBuilder.AlterColumn<string>(
            name: "PassportNumber",
            table: "Veterinarians",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "FullName",
            table: "Veterinarians",
            type: "nvarchar(150)",
            maxLength: 150,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Specializations",
            type: "nvarchar(150)",
            maxLength: 150,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Pets",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "Phone",
            table: "Owners",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "FullName",
            table: "Owners",
            type: "nvarchar(150)",
            maxLength: 150,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "Address",
            table: "Owners",
            type: "nvarchar(250)",
            maxLength: 250,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Breeds",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.CreateIndex(
            name: "IX_Veterinarians_PassportNumber",
            table: "Veterinarians",
            column: "PassportNumber",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Veterinarians_PassportNumber",
            table: "Veterinarians");

        migrationBuilder.AlterColumn<string>(
            name: "PassportNumber",
            table: "Veterinarians",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20);

        migrationBuilder.AlterColumn<string>(
            name: "FullName",
            table: "Veterinarians",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(150)",
            oldMaxLength: 150);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Specializations",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(150)",
            oldMaxLength: 150);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Pets",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<string>(
            name: "Phone",
            table: "Owners",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(32)",
            oldMaxLength: 32);

        migrationBuilder.AlterColumn<string>(
            name: "FullName",
            table: "Owners",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(150)",
            oldMaxLength: 150);

        migrationBuilder.AlterColumn<string>(
            name: "Address",
            table: "Owners",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(250)",
            oldMaxLength: 250,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Breeds",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);
    }
}
