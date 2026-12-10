using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dfe.Academies.Academisation.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameSignificantChangeApplicationImportLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "SignificantChangeApplicationTransmissionLog",
                schema: "academisation",
                newName: "SignificantChangeApplicationImportLog");

            migrationBuilder.RenameIndex(
                name: "IX_SignificantChangeApplicationTransmissionLog_ApplicationId",
                schema: "academisation",
                table: "SignificantChangeApplicationImportLog",
                newName: "IX_SignificantChangeApplicationImportLog_ApplicationId");

            migrationBuilder.RenameIndex(
                name: "IX_SignificantChangeApplicationTransmissionLog_SignificantChangeProjectId",
                schema: "academisation",
                table: "SignificantChangeApplicationImportLog",
                newName: "IX_SignificantChangeApplicationImportLog_SignificantChangeProjectId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "SignificantChangeApplicationImportLog",
                schema: "academisation",
                newName: "SignificantChangeApplicationTransmissionLog");

            migrationBuilder.RenameIndex(
                name: "IX_SignificantChangeApplicationImportLog_ApplicationId",
                schema: "academisation",
                table: "SignificantChangeApplicationTransmissionLog",
                newName: "IX_SignificantChangeApplicationTransmissionLog_ApplicationId");

            migrationBuilder.RenameIndex(
                name: "IX_SignificantChangeApplicationImportLog_SignificantChangeProjectId",
                schema: "academisation",
                table: "SignificantChangeApplicationTransmissionLog",
                newName: "IX_SignificantChangeApplicationTransmissionLog_SignificantChangeProjectId");
        }
    }
}
