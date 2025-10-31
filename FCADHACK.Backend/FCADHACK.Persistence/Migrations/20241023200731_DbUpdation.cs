using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FCADHACK.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DbUpdation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "FiltrationRules",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "AdditionDateTime",
                table: "FilteredMessageLog",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<List<string>>(
                name: "AdditionalInfo",
                table: "FilteredMessageLog",
                type: "text[]",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "FilteredMessageLog",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Endpoint",
                table: "FilteredMessageLog",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Login",
                table: "FilteredMessageLog",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SupportLevel",
                table: "FilteredMessageLog",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "FilteredMessageLog",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "DataSources",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "DataSources",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_FiltrationRules_Name",
                table: "FiltrationRules",
                column: "Name");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_DataSources_Name",
                table: "DataSources",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AK_FiltrationRules_Name",
                table: "FiltrationRules");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_DataSources_Name",
                table: "DataSources");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "FiltrationRules");

            migrationBuilder.DropColumn(
                name: "AdditionDateTime",
                table: "FilteredMessageLog");

            migrationBuilder.DropColumn(
                name: "AdditionalInfo",
                table: "FilteredMessageLog");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "FilteredMessageLog");

            migrationBuilder.DropColumn(
                name: "Endpoint",
                table: "FilteredMessageLog");

            migrationBuilder.DropColumn(
                name: "Login",
                table: "FilteredMessageLog");

            migrationBuilder.DropColumn(
                name: "SupportLevel",
                table: "FilteredMessageLog");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "FilteredMessageLog");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "DataSources");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "DataSources");
        }
    }
}
