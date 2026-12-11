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

            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_SignificantChangeApplicationTransmissionLog_ApplicationId'
                      AND object_id = OBJECT_ID('[academisation].[SignificantChangeApplicationImportLog]')
                )
                BEGIN
                    EXEC sp_rename
                        N'[academisation].[SignificantChangeApplicationImportLog].[IX_SignificantChangeApplicationTransmissionLog_ApplicationId]',
                        N'IX_SignificantChangeApplicationImportLog_ApplicationId',
                        N'INDEX';
                END
                """);

            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_SignificantChangeApplicationTransmissionLog_SignificantChangeProjectId'
                      AND object_id = OBJECT_ID('[academisation].[SignificantChangeApplicationImportLog]')
                )
                BEGIN
                    EXEC sp_rename
                        N'[academisation].[SignificantChangeApplicationImportLog].[IX_SignificantChangeApplicationTransmissionLog_SignificantChangeProjectId]',
                        N'IX_SignificantChangeApplicationImportLog_SignificantChangeProjectId',
                        N'INDEX';
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "SignificantChangeApplicationImportLog",
                schema: "academisation",
                newName: "SignificantChangeApplicationTransmissionLog");

            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_SignificantChangeApplicationImportLog_ApplicationId'
                      AND object_id = OBJECT_ID('[academisation].[SignificantChangeApplicationTransmissionLog]')
                )
                BEGIN
                    EXEC sp_rename
                        N'[academisation].[SignificantChangeApplicationTransmissionLog].[IX_SignificantChangeApplicationImportLog_ApplicationId]',
                        N'IX_SignificantChangeApplicationTransmissionLog_ApplicationId',
                        N'INDEX';
                END
                """);

            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_SignificantChangeApplicationImportLog_SignificantChangeProjectId'
                      AND object_id = OBJECT_ID('[academisation].[SignificantChangeApplicationTransmissionLog]')
                )
                BEGIN
                    EXEC sp_rename
                        N'[academisation].[SignificantChangeApplicationTransmissionLog].[IX_SignificantChangeApplicationImportLog_SignificantChangeProjectId]',
                        N'IX_SignificantChangeApplicationTransmissionLog_SignificantChangeProjectId',
                        N'INDEX';
                END
                """);
        }
    }
}
