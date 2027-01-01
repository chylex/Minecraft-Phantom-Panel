using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phantom.Controller.Database.Postgres.Migrations;

/// <inheritdoc />
public partial class _20270101042103_StringLengthLimits : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "PermissionId",
            schema: "identity",
            table: "UserPermissions",
            type: "character varying(64)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "PermissionId",
            schema: "identity",
            table: "RolePermissions",
            type: "character varying(64)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "Id",
            schema: "identity",
            table: "Permissions",
            type: "character varying(64)",
            maxLength: 64,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "MinecraftVersion",
            schema: "agents",
            table: "Instances",
            type: "character varying(64)",
            maxLength: 64,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "JvmArguments",
            schema: "agents",
            table: "Instances",
            type: "character varying(15000)",
            maxLength: 15000,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "InstanceName",
            schema: "agents",
            table: "Instances",
            type: "character varying(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "SubjectId",
            schema: "system",
            table: "EventLog",
            type: "character varying(64)",
            maxLength: 64,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "SubjectId",
            schema: "system",
            table: "AuditLog",
            type: "character varying(64)",
            maxLength: 64,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            schema: "agents",
            table: "Agents",
            type: "character varying(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "BuildVersion",
            schema: "agents",
            table: "Agents",
            type: "character varying(255)",
            maxLength: 255,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "PermissionId",
            schema: "identity",
            table: "UserPermissions",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(64)");

        migrationBuilder.AlterColumn<string>(
            name: "PermissionId",
            schema: "identity",
            table: "RolePermissions",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(64)");

        migrationBuilder.AlterColumn<string>(
            name: "Id",
            schema: "identity",
            table: "Permissions",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(64)",
            oldMaxLength: 64);

        migrationBuilder.AlterColumn<string>(
            name: "MinecraftVersion",
            schema: "agents",
            table: "Instances",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(64)",
            oldMaxLength: 64);

        migrationBuilder.AlterColumn<string>(
            name: "JvmArguments",
            schema: "agents",
            table: "Instances",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(15000)",
            oldMaxLength: 15000);

        migrationBuilder.AlterColumn<string>(
            name: "InstanceName",
            schema: "agents",
            table: "Instances",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<string>(
            name: "SubjectId",
            schema: "system",
            table: "EventLog",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(64)",
            oldMaxLength: 64);

        migrationBuilder.AlterColumn<string>(
            name: "SubjectId",
            schema: "system",
            table: "AuditLog",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(64)",
            oldMaxLength: 64);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            schema: "agents",
            table: "Agents",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<string>(
            name: "BuildVersion",
            schema: "agents",
            table: "Agents",
            type: "text",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(255)",
            oldMaxLength: 255,
            oldNullable: true);
    }
}
