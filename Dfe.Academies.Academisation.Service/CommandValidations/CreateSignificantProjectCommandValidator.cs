using Dfe.Academies.Academisation.Service.Commands.SignificantChange;
using FluentValidation;

namespace Dfe.Academies.Academisation.Service.CommandValidations
{
	public class CreateSignificantProjectCommandValidator : AbstractValidator<CreateSignificantProjectCommand>
	{
		private const int MaxOptionalTextLength = 5000;

		public CreateSignificantProjectCommandValidator()
		{

			RuleFor(x => x.Route)
				.NotEmpty()
				.WithMessage("Route must not be empty");

			RuleFor(x => x.Tier)
				.InclusiveBetween((byte)1, (byte)3)
				.WithMessage("Tier must be 1, 2 or 3");

			RuleFor(x => x.Urn)
				.InclusiveBetween(100000, 199999)
				.WithMessage("Urn must be 6 digits and start with a 1");

			RuleFor(x => x.TrustUkprn)
				.NotNull().WithMessage("TrustUkprn must not be null")
				.Length(8).WithMessage("TrustUkprn must be length 8")
				.Must(m => m != null && m.StartsWith('1')).WithMessage("TrustUkprn must start with a 1");

			RuleFor(x => x.ApplicationId)
				.NotEmpty()
				.MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.ApplicationReference)
				.NotEmpty()
				.MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SubmittedByEmail).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SubmittedByFullName).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.ProposedAdmissionsChanges).MaximumLength(MaxOptionalTextLength);
			RuleForEach(x => x.DraftAdmissionsArrangementsFileIds).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.ConsultationOutcomesSummary).MaximumLength(MaxOptionalTextLength);
			RuleForEach(x => x.ConsultationEvidenceFileIds).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.LocalAuthorityObjections).MaximumLength(MaxOptionalTextLength);
			RuleForEach(x => x.NoLocalAuthorityObjectionsEvidenceFileIds).MaximumLength(MaxOptionalTextLength);
			RuleForEach(x => x.ReligiousBodyConsentSecuredEvidenceFileIds).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.ReligiousBodyConsentNotSecuredReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.RemovingSixthForm).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SpecialistBaseParentalEngagement).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.OfstedOutcomeIfKnown).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SenProvision).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SignificantChangeDescriptionAndRationale).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SpecialistBaseCurriculumOffer).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SpecialistBasePupilOutcomesAndProgress).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.LocalAreaSendPlanIntegration).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteChangeType).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteUse).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteAdmissionChangesReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSitePupilMovementReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteFacilitiesUse).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteAccessibilityReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteCapacityReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteCurriculumSuitabilityReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.GovernanceAndLeadership).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteProvisionManagement).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteSafeguardingResponsibility).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteMainstreamSupportReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteAccommodationAgreementReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SatelliteSiteParentAndPupilViews).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SpecialistBaseChangeType).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.LocalAuthorityPlacements).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.IntegrationWithSchoolCommunity).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.LargeSpecialistBaseJustification).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.EligibleForInterventionMeasuresReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.NotMeetIndependentSchoolStandardsReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.NotComplyWithFireSafetyOrderReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.SenMainstreamPupilPlaceChangeType).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.PsedImpactMitigation).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.PublicSectorEqualityDutyStatement).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.PupilEquityConsiderations).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.LandTransactionProposalNotSubmittedReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.PlanningPermissionNotObtainedReason).MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.FundingDetails).MaximumLength(MaxOptionalTextLength);
		}
	}
}
