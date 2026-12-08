using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dfe.Academies.Academisation.Data.Migrations
{
    /// <inheritdoc />
    public partial class SignificantChangeFileIdListsAndPsedStatement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReligiousBodyConsentSecuredEvidenceFileId",
                schema: "academisation",
                table: "SignificantChangeProject",
                newName: "ReligiousBodyConsentSecuredEvidenceFileIds");

            migrationBuilder.RenameColumn(
                name: "NoLocalAuthorityObjectionsEvidenceFileId",
                schema: "academisation",
                table: "SignificantChangeProject",
                newName: "NoLocalAuthorityObjectionsEvidenceFileIds");

            migrationBuilder.RenameColumn(
                name: "DraftAdmissionsArrangementsFileId",
                schema: "academisation",
                table: "SignificantChangeProject",
                newName: "DraftAdmissionsArrangementsFileIds");

            migrationBuilder.RenameColumn(
                name: "ConsultationEvidenceFileId",
                schema: "academisation",
                table: "SignificantChangeProject",
                newName: "ConsultationEvidenceFileIds");

            migrationBuilder.Sql("""
                UPDATE [academisation].[SignificantChangeProject]
                SET [DraftAdmissionsArrangementsFileIds] = '["' + [DraftAdmissionsArrangementsFileIds] + '"]'
                WHERE [DraftAdmissionsArrangementsFileIds] IS NOT NULL;

                UPDATE [academisation].[SignificantChangeProject]
                SET [ConsultationEvidenceFileIds] = '["' + [ConsultationEvidenceFileIds] + '"]'
                WHERE [ConsultationEvidenceFileIds] IS NOT NULL;

                UPDATE [academisation].[SignificantChangeProject]
                SET [NoLocalAuthorityObjectionsEvidenceFileIds] = '["' + [NoLocalAuthorityObjectionsEvidenceFileIds] + '"]'
                WHERE [NoLocalAuthorityObjectionsEvidenceFileIds] IS NOT NULL;

                UPDATE [academisation].[SignificantChangeProject]
                SET [ReligiousBodyConsentSecuredEvidenceFileIds] = '["' + [ReligiousBodyConsentSecuredEvidenceFileIds] + '"]'
                WHERE [ReligiousBodyConsentSecuredEvidenceFileIds] IS NOT NULL;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "PublicSectorEqualityDutyStatement",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReligiousBodyConsentSecuredEvidenceFileIds",
                schema: "academisation",
                table: "SignificantChangeProject",
                newName: "ReligiousBodyConsentSecuredEvidenceFileId");

            migrationBuilder.RenameColumn(
                name: "NoLocalAuthorityObjectionsEvidenceFileIds",
                schema: "academisation",
                table: "SignificantChangeProject",
                newName: "NoLocalAuthorityObjectionsEvidenceFileId");

            migrationBuilder.RenameColumn(
                name: "DraftAdmissionsArrangementsFileIds",
                schema: "academisation",
                table: "SignificantChangeProject",
                newName: "DraftAdmissionsArrangementsFileId");

            migrationBuilder.RenameColumn(
                name: "ConsultationEvidenceFileIds",
                schema: "academisation",
                table: "SignificantChangeProject",
                newName: "ConsultationEvidenceFileId");

            migrationBuilder.AlterColumn<bool>(
                name: "PublicSectorEqualityDutyStatement",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
