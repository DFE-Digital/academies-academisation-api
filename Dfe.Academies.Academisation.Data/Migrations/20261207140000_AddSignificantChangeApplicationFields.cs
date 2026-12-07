using Dfe.Academies.Academisation.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dfe.Academies.Academisation.Data.Migrations
{
    [DbContext(typeof(AcademisationContext))]
    [Migration("20261207140000_AddSignificantChangeApplicationFields")]
    public partial class AddSignificantChangeApplicationFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ChangeImpactSenProvision",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdmissionAndCurriculumArrangements",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ConsultationEndDate",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConsultationEvidenceFileId",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConsultationOutcomesSummary",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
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
                name: "DraftAdmissionsArrangementsFileId",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "SignificantChangeDate",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "date",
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
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FundingDetails",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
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
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IntegrationWithSchoolCommunity",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "InspectionInLastTwoMonths",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LandTransactionProposalNotSubmittedReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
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
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalAreaSendPlanIntegration",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalAuthorityObjections",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalAuthorityPlacements",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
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
                name: "NoLocalAuthorityObjectionsEvidenceFileId",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NotComplyWithFireSafetyOrderReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NotMeetIndependentSchoolStandardsReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OfstedOutcomeIfKnown",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhysicalCharacteristicsAndUseOfFacilities",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlanningPermissionNotObtainedReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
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
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PublicSectorEqualityDutyStatement",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PupilEquityConsiderations",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PsedImpactMitigation",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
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
                name: "ReligiousBodyConsentNotSecuredReason",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReligiousBodyConsentSecuredEvidenceFileId",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RemovingSixthForm",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequestAdmissionsVariation",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SatelliteSiteChangeType",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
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
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SenProvision",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SignificantChangeAlreadyMade",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SignificantChangeDescriptionAndRationale",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialistBaseChangeType",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialistBaseCurriculumOffer",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialistBaseParentalEngagement",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialistBasePupilOutcomesAndProgress",
                schema: "academisation",
                table: "SignificantChangeProject",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialSchoolSatelliteProvisionDetails",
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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "ChangeImpactSenProvision", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "AdmissionAndCurriculumArrangements", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ConsultationEndDate", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ConsultationEvidenceFileId", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ConsultationOutcomesSummary", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ConsultationStartDate", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ContinueComplyWithFireSafetyOrder", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ContinueMeetIndependentSchoolStandards", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "DraftAdmissionsArrangementsFileId", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SignificantChangeDate", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "EligibleForInterventionMeasures", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "EligibleForInterventionMeasuresReason", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "FundingDetails", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "FundingRequired", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "FundingSecured", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "GovernanceAndLeadership", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "IntegrationWithSchoolCommunity", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "InspectionInLastTwoMonths", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "LandTransactionProposalNotSubmittedReason", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "LandTransactionProposalRequired", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "LandTransactionProposalSubmitted", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "LargeSpecialistBaseJustification", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "LocalAreaSendPlanIntegration", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "LocalAuthorityObjections", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "LocalAuthorityPlacements", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "LocalAuthorityRaisedAnyObjections", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "NewSixthFormWithoutExternalPan", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "NoLocalAuthorityObjectionsEvidenceFileId", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "NotComplyWithFireSafetyOrderReason", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "NotMeetIndependentSchoolStandardsReason", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "OfstedOutcomeIfKnown", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "PhysicalCharacteristicsAndUseOfFacilities", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "PlanningPermissionNotObtainedReason", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "PlanningPermissionObtained", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "PlanningPermissionRequired", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ProposedAdmissionsChanges", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "PublicSectorEqualityDutyStatement", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "PupilEquityConsiderations", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "PsedImpactMitigation", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ReligiousBodyConsentRequired", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ReligiousBodyConsentSecured", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ReligiousBodyConsentNotSecuredReason", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ReligiousBodyConsentSecuredEvidenceFileId", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "RemovingSixthForm", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "RequestAdmissionsVariation", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SatelliteSiteChangeType", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SatelliteSiteUsedForSpecialSchoolProvision", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SenMainstreamPupilPlaceChangeType", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SenProvision", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SignificantChangeAlreadyMade", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SignificantChangeDescriptionAndRationale", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SpecialistBaseChangeType", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SpecialistBaseCurriculumOffer", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SpecialistBaseParentalEngagement", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SpecialistBasePupilOutcomesAndProgress", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SpecialSchoolSatelliteProvisionDetails", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SubmittedByEmail", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SubmittedByFullName", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SubmittedByUserId", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "SubmittedOn", schema: "academisation", table: "SignificantChangeProject");
            migrationBuilder.DropColumn(name: "ThreeWeekConsultationCompleted", schema: "academisation", table: "SignificantChangeProject");
        }
    }
}
