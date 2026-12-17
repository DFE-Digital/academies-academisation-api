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

		ValidateNarrative(errors, nameof(command.SubmittedByEmail), command.SubmittedByEmail);
		ValidateNarrative(errors, nameof(command.SubmittedByFullName), command.SubmittedByFullName);
		ValidateNarrative(errors, nameof(command.ProposedAdmissionsChanges), command.ProposedAdmissionsChanges);
		ValidateFileIds(errors, nameof(command.DraftAdmissionsArrangementsFileIds), command.DraftAdmissionsArrangementsFileIds);
		ValidateNarrative(errors, nameof(command.ConsultationOutcomesSummary), command.ConsultationOutcomesSummary);
		ValidateFileIds(errors, nameof(command.ConsultationEvidenceFileIds), command.ConsultationEvidenceFileIds);
		ValidateNarrative(errors, nameof(command.LocalAuthorityObjections), command.LocalAuthorityObjections);
		ValidateFileIds(errors, nameof(command.NoLocalAuthorityObjectionsEvidenceFileIds), command.NoLocalAuthorityObjectionsEvidenceFileIds);
		ValidateFileIds(errors, nameof(command.ReligiousBodyConsentSecuredEvidenceFileIds), command.ReligiousBodyConsentSecuredEvidenceFileIds);
		ValidateNarrative(errors, nameof(command.ReligiousBodyConsentNotSecuredReason), command.ReligiousBodyConsentNotSecuredReason);
		ValidateNarrative(errors, nameof(command.RemovingSixthForm), command.RemovingSixthForm);
		ValidateNarrative(errors, nameof(command.SpecialistBaseParentalEngagement), command.SpecialistBaseParentalEngagement);
		ValidateNarrative(errors, nameof(command.OfstedOutcomeIfKnown), command.OfstedOutcomeIfKnown);
		ValidateNarrative(errors, nameof(command.SenProvision), command.SenProvision);
		ValidateNarrative(errors, nameof(command.SignificantChangeDescriptionAndRationale), command.SignificantChangeDescriptionAndRationale);
		ValidateNarrative(errors, nameof(command.SpecialistBaseCurriculumOffer), command.SpecialistBaseCurriculumOffer);
		ValidateNarrative(errors, nameof(command.SpecialistBasePupilOutcomesAndProgress), command.SpecialistBasePupilOutcomesAndProgress);
		ValidateNarrative(errors, nameof(command.LocalAreaSendPlanIntegration), command.LocalAreaSendPlanIntegration);
		ValidateNarrative(errors, nameof(command.SatelliteSiteChangeType), command.SatelliteSiteChangeType);
		ValidateNarrative(errors, nameof(command.SatelliteSiteUse), command.SatelliteSiteUse);
		ValidateNarrative(errors, nameof(command.SatelliteSiteAdmissionChangesReason), command.SatelliteSiteAdmissionChangesReason);
		ValidateNarrative(errors, nameof(command.SatelliteSitePupilMovementReason), command.SatelliteSitePupilMovementReason);
		ValidateNarrative(errors, nameof(command.SatelliteSiteFacilitiesUse), command.SatelliteSiteFacilitiesUse);
		ValidateNarrative(errors, nameof(command.SatelliteSiteAccessibilityReason), command.SatelliteSiteAccessibilityReason);
		ValidateNarrative(errors, nameof(command.SatelliteSiteCapacityReason), command.SatelliteSiteCapacityReason);
		ValidateNarrative(errors, nameof(command.SatelliteSiteCurriculumSuitabilityReason), command.SatelliteSiteCurriculumSuitabilityReason);
		ValidateNarrative(errors, nameof(command.GovernanceAndLeadership), command.GovernanceAndLeadership);
		ValidateNarrative(errors, nameof(command.SatelliteSiteProvisionManagement), command.SatelliteSiteProvisionManagement);
		ValidateNarrative(errors, nameof(command.SatelliteSiteSafeguardingResponsibility), command.SatelliteSiteSafeguardingResponsibility);
		ValidateNarrative(errors, nameof(command.SatelliteSiteMainstreamSupportReason), command.SatelliteSiteMainstreamSupportReason);
		ValidateNarrative(errors, nameof(command.SatelliteSiteAccommodationAgreementReason), command.SatelliteSiteAccommodationAgreementReason);
		ValidateNarrative(errors, nameof(command.SatelliteSiteParentAndPupilViews), command.SatelliteSiteParentAndPupilViews);
		ValidateNarrative(errors, nameof(command.SpecialistBaseChangeType), command.SpecialistBaseChangeType);
		ValidateNarrative(errors, nameof(command.LocalAuthorityPlacements), command.LocalAuthorityPlacements);
		ValidateNarrative(errors, nameof(command.IntegrationWithSchoolCommunity), command.IntegrationWithSchoolCommunity);
		ValidateNarrative(errors, nameof(command.LargeSpecialistBaseJustification), command.LargeSpecialistBaseJustification);
		ValidateNarrative(errors, nameof(command.EligibleForInterventionMeasuresReason), command.EligibleForInterventionMeasuresReason);
		ValidateNarrative(errors, nameof(command.NotMeetIndependentSchoolStandardsReason), command.NotMeetIndependentSchoolStandardsReason);
		ValidateNarrative(errors, nameof(command.NotComplyWithFireSafetyOrderReason), command.NotComplyWithFireSafetyOrderReason);
		ValidateNarrative(errors, nameof(command.SenMainstreamPupilPlaceChangeType), command.SenMainstreamPupilPlaceChangeType);
		ValidateNarrative(errors, nameof(command.PublicSectorEqualityDutyStatement), command.PublicSectorEqualityDutyStatement);
		ValidateNarrative(errors, nameof(command.PsedImpactMitigation), command.PsedImpactMitigation);
		ValidateNarrative(errors, nameof(command.PupilEquityConsiderations), command.PupilEquityConsiderations);
		ValidateNarrative(errors, nameof(command.LandTransactionProposalNotSubmittedReason), command.LandTransactionProposalNotSubmittedReason);
		ValidateNarrative(errors, nameof(command.PlanningPermissionNotObtainedReason), command.PlanningPermissionNotObtainedReason);
		ValidateNarrative(errors, nameof(command.FundingDetails), command.FundingDetails);
		ValidateEnumValue(
			warnings,
			nameof(command.PublicSectorEqualityDutyStatement),
			command.PublicSectorEqualityDutyStatement,
			ValidPublicSectorEqualityDutyStatements);

		AppendSupplementaryWarnings(command.SupplementaryImportWarnings, warnings);

		return new SupplementaryImportValidationResult(errors, warnings);
	}

	private static void ValidateNarrative(
		List<SignificantChangeApplicationImportError> errors,
		string propertyName,
		string? value)
	{
		if (value is null || value.Length <= MaxNarrativeLength)
		{
			return;
		}

		errors.Add(new SignificantChangeApplicationImportError(
			propertyName,
			"MAX_LENGTH_EXCEEDED",
			$"{propertyName} exceeds the maximum length.",
			$"<= {MaxNarrativeLength} characters",
			value.Length));
	}

	private static void ValidateFileIds(
		List<SignificantChangeApplicationImportError> errors,
		string propertyName,
		List<string>? values)
	{
		if (values is null)
		{
			return;
		}

		for (int index = 0; index < values.Count; index++)
		{
			string? value = values[index];
			if (value is null || value.Length <= MaxNarrativeLength)
			{
				continue;
			}

			errors.Add(new SignificantChangeApplicationImportError(
				$"{propertyName}[{index}]",
				"MAX_LENGTH_EXCEEDED",
				$"{propertyName}[{index}] exceeds the maximum length.",
				$"<= {MaxNarrativeLength} characters",
				value.Length));
		}
	}

	private static void ValidateEnumValue(
		List<SignificantChangeApplicationImportError> warnings,
		string propertyName,
		string? value,
		IReadOnlySet<string> allowedValues)
	{
		if (value is null || allowedValues.Contains(value))
		{
			return;
		}

		warnings.Add(new SignificantChangeApplicationImportError(
			propertyName,
			"UNRECOGNISED_ENUM_VALUE",
			$"{propertyName} contains an unrecognised value. The original value has been preserved.",
			string.Join(", ", allowedValues)));
	}

	private static void AppendSupplementaryWarnings(
		IReadOnlyCollection<SignificantChangeSupplementaryImportIssue>? supplementaryImportWarnings,
		List<SignificantChangeApplicationImportError> warnings)
	{
		if (supplementaryImportWarnings is null || supplementaryImportWarnings.Count == 0)
		{
			return;
		}

		warnings.AddRange(supplementaryImportWarnings.Select(warning =>
			new SignificantChangeApplicationImportError(
				warning.PropertyName,
				warning.ErrorCode,
				warning.ErrorMessage)));
	}
}

internal sealed record SupplementaryImportValidationResult(
	IReadOnlyList<SignificantChangeApplicationImportError> Errors,
	IReadOnlyList<SignificantChangeApplicationImportError> Warnings);
