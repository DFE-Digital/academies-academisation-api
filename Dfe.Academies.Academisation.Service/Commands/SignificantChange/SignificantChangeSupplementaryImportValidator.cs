using Dfe.Academies.Academisation.Domain.SignificantChange;
using System.Linq;

namespace Dfe.Academies.Academisation.Service.Commands.SignificantChange;

internal static class SignificantChangeSupplementaryImportValidator
{
	private const int MaxNarrativeLength = 5000;
	private static readonly HashSet<string> ValidPublicSectorEqualityDutyStatements = new(StringComparer.Ordinal)
	{
		"unlikelyDisproportionateImpact",
		"impactsNotDisproportionateOnBalance",
		"likelyDisproportionateImpact"
	};

	public static SupplementaryImportValidationResult Validate(CreateSignificantProjectCommand command)
	{
		var errors = new List<SignificantChangeApplicationImportError>();
		var warnings = new List<SignificantChangeApplicationImportError>();

		void ValidateNarrative(string propertyName, string? value)
		{
			if (value is not null && value.Length > MaxNarrativeLength)
			{
				errors.Add(new SignificantChangeApplicationImportError(
					propertyName,
					"MAX_LENGTH_EXCEEDED",
					$"{propertyName} exceeds the maximum length.",
					$"<= {MaxNarrativeLength} characters",
					value.Length));
			}
		}

		void ValidateFileIds(string propertyName, List<string>? values)
		{
			if (values is null)
			{
				return;
			}

			for (int index = 0; index < values.Count; index++)
			{
				string? value = values[index];
				if (value is not null && value.Length > MaxNarrativeLength)
				{
					errors.Add(new SignificantChangeApplicationImportError(
						$"{propertyName}[{index}]",
						"MAX_LENGTH_EXCEEDED",
						$"{propertyName}[{index}] exceeds the maximum length.",
						$"<= {MaxNarrativeLength} characters",
						value.Length));
				}
			}
		}

		void ValidateEnumValue(string propertyName, string? value, IReadOnlySet<string> allowedValues)
		{
			if (value is null)
			{
				return;
			}

			if (allowedValues.Contains(value))
			{
				return;
			}

			errors.Add(new SignificantChangeApplicationImportError(
				propertyName,
				"INVALID_ENUM_VALUE",
				$"{propertyName} contains an unsupported value.",
				string.Join(", ", allowedValues)));
		}

		ValidateNarrative(nameof(command.SubmittedByEmail), command.SubmittedByEmail);
		ValidateNarrative(nameof(command.SubmittedByFullName), command.SubmittedByFullName);
		ValidateNarrative(nameof(command.ProposedAdmissionsChanges), command.ProposedAdmissionsChanges);
		ValidateFileIds(nameof(command.DraftAdmissionsArrangementsFileIds), command.DraftAdmissionsArrangementsFileIds);
		ValidateNarrative(nameof(command.ConsultationOutcomesSummary), command.ConsultationOutcomesSummary);
		ValidateFileIds(nameof(command.ConsultationEvidenceFileIds), command.ConsultationEvidenceFileIds);
		ValidateNarrative(nameof(command.LocalAuthorityObjections), command.LocalAuthorityObjections);
		ValidateFileIds(nameof(command.NoLocalAuthorityObjectionsEvidenceFileIds), command.NoLocalAuthorityObjectionsEvidenceFileIds);
		ValidateFileIds(nameof(command.ReligiousBodyConsentSecuredEvidenceFileIds), command.ReligiousBodyConsentSecuredEvidenceFileIds);
		ValidateNarrative(nameof(command.ReligiousBodyConsentNotSecuredReason), command.ReligiousBodyConsentNotSecuredReason);
		ValidateNarrative(nameof(command.RemovingSixthForm), command.RemovingSixthForm);
		ValidateNarrative(nameof(command.SpecialistBaseParentalEngagement), command.SpecialistBaseParentalEngagement);
		ValidateNarrative(nameof(command.OfstedOutcomeIfKnown), command.OfstedOutcomeIfKnown);
		ValidateNarrative(nameof(command.SenProvision), command.SenProvision);
		ValidateNarrative(nameof(command.SignificantChangeDescriptionAndRationale), command.SignificantChangeDescriptionAndRationale);
		ValidateNarrative(nameof(command.SpecialistBaseCurriculumOffer), command.SpecialistBaseCurriculumOffer);
		ValidateNarrative(nameof(command.SpecialistBasePupilOutcomesAndProgress), command.SpecialistBasePupilOutcomesAndProgress);
		ValidateNarrative(nameof(command.LocalAreaSendPlanIntegration), command.LocalAreaSendPlanIntegration);
		ValidateNarrative(nameof(command.SatelliteSiteChangeType), command.SatelliteSiteChangeType);
		ValidateNarrative(nameof(command.SatelliteSiteUse), command.SatelliteSiteUse);
		ValidateNarrative(nameof(command.SatelliteSiteAdmissionChangesReason), command.SatelliteSiteAdmissionChangesReason);
		ValidateNarrative(nameof(command.SatelliteSitePupilMovementReason), command.SatelliteSitePupilMovementReason);
		ValidateNarrative(nameof(command.SatelliteSiteFacilitiesUse), command.SatelliteSiteFacilitiesUse);
		ValidateNarrative(nameof(command.SatelliteSiteAccessibilityReason), command.SatelliteSiteAccessibilityReason);
		ValidateNarrative(nameof(command.SatelliteSiteCapacityReason), command.SatelliteSiteCapacityReason);
		ValidateNarrative(nameof(command.SatelliteSiteCurriculumSuitabilityReason), command.SatelliteSiteCurriculumSuitabilityReason);
		ValidateNarrative(nameof(command.GovernanceAndLeadership), command.GovernanceAndLeadership);
		ValidateNarrative(nameof(command.SatelliteSiteProvisionManagement), command.SatelliteSiteProvisionManagement);
		ValidateNarrative(nameof(command.SatelliteSiteSafeguardingResponsibility), command.SatelliteSiteSafeguardingResponsibility);
		ValidateNarrative(nameof(command.SatelliteSiteMainstreamSupportReason), command.SatelliteSiteMainstreamSupportReason);
		ValidateNarrative(nameof(command.SatelliteSiteAccommodationAgreementReason), command.SatelliteSiteAccommodationAgreementReason);
		ValidateNarrative(nameof(command.SatelliteSiteParentAndPupilViews), command.SatelliteSiteParentAndPupilViews);
		ValidateNarrative(nameof(command.SpecialistBaseChangeType), command.SpecialistBaseChangeType);
		ValidateNarrative(nameof(command.LocalAuthorityPlacements), command.LocalAuthorityPlacements);
		ValidateNarrative(nameof(command.IntegrationWithSchoolCommunity), command.IntegrationWithSchoolCommunity);
		ValidateNarrative(nameof(command.LargeSpecialistBaseJustification), command.LargeSpecialistBaseJustification);
		ValidateNarrative(nameof(command.EligibleForInterventionMeasuresReason), command.EligibleForInterventionMeasuresReason);
		ValidateNarrative(nameof(command.NotMeetIndependentSchoolStandardsReason), command.NotMeetIndependentSchoolStandardsReason);
		ValidateNarrative(nameof(command.NotComplyWithFireSafetyOrderReason), command.NotComplyWithFireSafetyOrderReason);
		ValidateNarrative(nameof(command.SenMainstreamPupilPlaceChangeType), command.SenMainstreamPupilPlaceChangeType);
		ValidateNarrative(nameof(command.PublicSectorEqualityDutyStatement), command.PublicSectorEqualityDutyStatement);
		ValidateNarrative(nameof(command.PsedImpactMitigation), command.PsedImpactMitigation);
		ValidateNarrative(nameof(command.PupilEquityConsiderations), command.PupilEquityConsiderations);
		ValidateNarrative(nameof(command.LandTransactionProposalNotSubmittedReason), command.LandTransactionProposalNotSubmittedReason);
		ValidateNarrative(nameof(command.PlanningPermissionNotObtainedReason), command.PlanningPermissionNotObtainedReason);
		ValidateNarrative(nameof(command.FundingDetails), command.FundingDetails);
		ValidateEnumValue(
			nameof(command.PublicSectorEqualityDutyStatement),
			command.PublicSectorEqualityDutyStatement,
			ValidPublicSectorEqualityDutyStatements);

		List<SignificantChangeSupplementaryImportIssue> supplementaryImportWarnings = command.SupplementaryImportWarnings ?? new List<SignificantChangeSupplementaryImportIssue>();
		if (supplementaryImportWarnings.Count > 0)
		{
			warnings.AddRange(supplementaryImportWarnings.Select(warning =>
				new SignificantChangeApplicationImportError(
					warning.PropertyName,
					warning.ErrorCode,
					warning.ErrorMessage)));
		}

		return new SupplementaryImportValidationResult(errors, warnings);
	}
}

internal sealed record SupplementaryImportValidationResult(
	IReadOnlyList<SignificantChangeApplicationImportError> Errors,
	IReadOnlyList<SignificantChangeApplicationImportError> Warnings);
