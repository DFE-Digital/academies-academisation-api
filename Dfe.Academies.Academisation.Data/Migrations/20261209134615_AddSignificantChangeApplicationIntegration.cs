using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dfe.Academies.Academisation.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSignificantChangeApplicationIntegration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ApplicationId",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationImportStatus",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "ChangeImpactSenProvision",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ConsultationEndDate",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConsultationEvidenceFileIds",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConsultationOutcomesSummary",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ConsultationStartDate",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ContinueComplyWithFireSafetyOrder",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ContinueMeetIndependentSchoolStandards",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DraftAdmissionsArrangementsFileIds",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EligibleForInterventionMeasures",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EligibleForInterventionMeasuresReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FundingDetails",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FundingRequired",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FundingSecured",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GovernanceAndLeadership",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "InspectionInLastTwoMonths",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IntegrationWithSchoolCommunity",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LandTransactionProposalNotSubmittedReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LandTransactionProposalRequired",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LandTransactionProposalSubmitted",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LargeSpecialistBaseJustification",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalAreaSendPlanIntegration",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalAuthorityObjections",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalAuthorityPlacements",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LocalAuthorityRaisedAnyObjections",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "NewSixthFormWithoutExternalPan",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoLocalAuthorityObjectionsEvidenceFileIds",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NotComplyWithFireSafetyOrderReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NotMeetIndependentSchoolStandardsReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OfstedOutcomeIfKnown",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlanningPermissionNotObtainedReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PlanningPermissionObtained",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PlanningPermissionRequired",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProposedAdmissionsChanges",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PsedImpactMitigation",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublicSectorEqualityDutyStatement",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PupilEquityConsiderations",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReligiousBodyConsentNotSecuredReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ReligiousBodyConsentRequired",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ReligiousBodyConsentSecured",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReligiousBodyConsentSecuredEvidenceFileIds",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RemovingSixthForm",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequestAdmissionsVariation",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteAccessibilityReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteAccommodationAgreementReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteAdmissionChangesReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteCapacityReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteChangeType",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteCurriculumSuitabilityReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteFacilitiesUse",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteMainstreamSupportReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteParentAndPupilViews",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteProvisionManagement",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSitePupilMovementReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteSafeguardingResponsibility",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteUse",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SatelliteSiteUsedForSpecialSchoolProvision",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SenMainstreamPupilPlaceChangeType",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SenProvision",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SignificantChangeAlreadyMade",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "SignificantChangeDate",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SignificantChangeDescriptionAndRationale",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialistBaseChangeType",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialistBaseCurriculumOffer",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialistBaseParentalEngagement",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialistBasePupilOutcomesAndProgress",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubmittedByEmail",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubmittedByFullName",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SubmittedByUserId",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "SubmittedOn",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ThreeWeekConsultationCompleted",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SignificantChangeApplicationTransmissionLog",
                schema: "academisation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ApplicationReference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ServiceBusMessageId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MessageSchemaVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SignificantChangeProjectId = table.Column<int>(type: "int", nullable: true),
                    AttemptNumber = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValidationErrorsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecoveryPayloadJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignificantChangeApplicationTransmissionLog", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SignificantChangeProject_ApplicationId",
                schema: "academisation",
                table: "SignificantChangeProject",
                column: "ApplicationId",
                unique: true,
                filter: "[ApplicationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SignificantChangeApplicationTransmissionLog_ApplicationId",
                schema: "academisation",
                table: "SignificantChangeApplicationTransmissionLog",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_SignificantChangeApplicationTransmissionLog_SignificantChangeProjectId",
                schema: "academisation",
                table: "SignificantChangeApplicationTransmissionLog",
                column: "SignificantChangeProjectId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SignificantChangeApplicationTransmissionLog",
                schema: "academisation");

            migrationBuilder.DropIndex(
                name: "IX_SignificantChangeProject_ApplicationId",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ApplicationImportStatus",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ChangeImpactSenProvision",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ConsultationEndDate",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ConsultationEvidenceFileIds",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ConsultationOutcomesSummary",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ConsultationStartDate",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ContinueComplyWithFireSafetyOrder",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ContinueMeetIndependentSchoolStandards",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "DraftAdmissionsArrangementsFileIds",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "EligibleForInterventionMeasures",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "EligibleForInterventionMeasuresReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "FundingDetails",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "FundingRequired",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "FundingSecured",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "GovernanceAndLeadership",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "InspectionInLastTwoMonths",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "IntegrationWithSchoolCommunity",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "LandTransactionProposalNotSubmittedReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "LandTransactionProposalRequired",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "LandTransactionProposalSubmitted",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "LargeSpecialistBaseJustification",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "LocalAreaSendPlanIntegration",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "LocalAuthorityObjections",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "LocalAuthorityPlacements",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "LocalAuthorityRaisedAnyObjections",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "NewSixthFormWithoutExternalPan",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "NoLocalAuthorityObjectionsEvidenceFileIds",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "NotComplyWithFireSafetyOrderReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "NotMeetIndependentSchoolStandardsReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "OfstedOutcomeIfKnown",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "PlanningPermissionNotObtainedReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "PlanningPermissionObtained",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "PlanningPermissionRequired",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ProposedAdmissionsChanges",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "PsedImpactMitigation",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "PublicSectorEqualityDutyStatement",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "PupilEquityConsiderations",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ReligiousBodyConsentNotSecuredReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ReligiousBodyConsentRequired",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ReligiousBodyConsentSecured",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ReligiousBodyConsentSecuredEvidenceFileIds",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "RemovingSixthForm",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "RequestAdmissionsVariation",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteAccessibilityReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteAccommodationAgreementReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteAdmissionChangesReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteCapacityReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteChangeType",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteCurriculumSuitabilityReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteFacilitiesUse",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteMainstreamSupportReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteParentAndPupilViews",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteProvisionManagement",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSitePupilMovementReason",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteSafeguardingResponsibility",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteUse",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SatelliteSiteUsedForSpecialSchoolProvision",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SenMainstreamPupilPlaceChangeType",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SenProvision",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SignificantChangeAlreadyMade",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SignificantChangeDate",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SignificantChangeDescriptionAndRationale",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SpecialistBaseChangeType",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SpecialistBaseCurriculumOffer",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SpecialistBaseParentalEngagement",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SpecialistBasePupilOutcomesAndProgress",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SubmittedByEmail",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SubmittedByFullName",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SubmittedByUserId",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "SubmittedOn",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.DropColumn(
                name: "ThreeWeekConsultationCompleted",
                schema: "academisation",
                table: "SignificantChangeProject");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationId",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
