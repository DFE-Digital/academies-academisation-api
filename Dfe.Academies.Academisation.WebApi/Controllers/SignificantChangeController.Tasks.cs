using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.Service.Commands.SignificantChange;
using Microsoft.AspNetCore.Mvc;

namespace Dfe.Academies.Academisation.WebApi.Controllers
{
	public partial class SignificantChangeController
	{
		[HttpPut("{id:int}/SetEqualitiesImpactAssessment", Name = "SetSignificantChangeEqualitiesImpactAssessment")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeEqualitiesImpactAssessment(
			int id,
			[FromBody] SetSignificantChangeEqualitiesImpactAssessmentPublicCommand request)
		{
			var command = new SetSignificantChangeEqualitiesImpactAssessmentCommand(
				id,
				request.EqualitiesImpactAssessmentCompleted,
				request.EqualitiesImpactAssessmentNoReason,
				request.EqualitiesImpactIdentified,
				request.EqualitiesLikelyDetails,
				request.EqualitiesSomeImpactDetails,
				request.EqualitiesImpactSupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetReligiousBodyConsultation", Name = "SetSignificantChangeReligiousBodyConsultation")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeReligiousBodyConsultation(
			int id,
			[FromBody] SetSignificantChangeReligiousBodyConsultationPublicCommand request)
		{
			var command = new SetSignificantChangeReligiousBodyConsultationCommand(
				id: id,
				trustConsultedReligiousBody: request.TrustConsultedReligiousBody,
				trustConsultedReligiousBodyNotConsultedReason: request.TrustConsultedReligiousBodyNotConsultedReason,
				religiousBodyRaisedObjection: request.ReligiousBodyRaisedObjection,
				religiousBodyRaisedObjectionReason: request.ReligiousBodyRaisedObjectionReason,
				religiousBodyConsentGranted: request.ReligiousBodyConsentGranted,
				religiousBodyConsentNotGrantedReason: request.ReligiousBodyConsentNotGrantedReason,
				supportingEvidenceSharepointLink: request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetOtherStakeholderEngagement", Name = "SetSignificantChangeOtherStakeholderEngagement")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeOtherStakeholderEngagement(
			int id,
			[FromBody] SetSignificantChangeOtherStakeholderEngagementPublicCommand request)
		{
			var command = new SetSignificantChangeOtherStakeholderEngagementCommand(
				id,
				request.TrustConsultedStakeholders,
				request.TrustConsultedStakeholdersNotConsultedReason,
				request.WereThereAnyObjectionsRaised,
				request.StakeholderObjectionsDetails,
				request.RelevantStakeholdersNotifiedOfAdmissionsChanges,
				request.RelevantStakeholdersNotifiedOfAdmissionsChangesReason,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetLocalAuthorityObjections", Name = "SetSignificantChangeLocalAuthorityObjections")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeLocalAuthorityObjections(
			int id,
			[FromBody] SetSignificantChangeLocalAuthorityObjectionsPublicCommand request)
		{
			var command = new SetSignificantChangeLocalAuthorityObjectionsCommand(
				id,
				request.LocalAuthorityRaisedObjections,
				request.LocalAuthorityObjectionsFurtherInformation,
				request.LocalAuthoritySupportingEvidenceLinkSharepointLink);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetSignificantChangeProjectDates", Name = "SetSignificantChangeProjectDates")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeProjectDates(int id,
			[FromBody] SetSignificantChangeProjectDatesPublicCommand request)
		{
			var command = new SetSignificantChangeProjectDatesCommand(
				id,
				request.ProposedDecisionDate,
				request.ProposedChangeDate);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetSignificantChangeLandTransaction", Name = "SetSignificantChangeLandTransaction")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeLandTransaction(int id, [FromBody] SetSignificantChangeLandTransactionPublicCommand request)
		{
			var command = new SetSignificantChangeLandTransactionCommand(
				id,
				request.LandTransactionApplication,
				request.LandTransactionApplicationAdditionalInfo,
				request.LandTransactionConsent,
				request.LandTransactionConsentAdditionalInfo,
				request.LandTransactionSupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetConsultationDuration", Name = "SetSignificantChangeConsultationDuration")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeConsultationDuration(
			int id,
			[FromBody] SetSignificantChangeConsultationDurationPublicCommand request)
		{
			var command = new SetSignificantChangeConsultationDurationCommand(
				id: id,
				consultationLastedMinimumThreeWeeks: request.ConsultationLastedMinimumThreeWeeks,
				consultationDurationNotMetReason: request.ConsultationDurationNotMetReason);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetPlanningPermission", Name = "SetSignificantChangePlanningPermission")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangePlanningPermission(
			int id,
			[FromBody] SetSignificantChangePlanningPermissionPublicCommand request)
		{
			var command = new SetSignificantChangePlanningPermissionCommand(id, request.PlanningPermissionAnswer, request.AdditionalInformation, request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetFunding", Name = "SetSignificantChangeFunding")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeFunding(
			int id,
			[FromBody] SetSignificantChangeFundingPublicCommand request)
		{
			var command = new SetSignificantChangeFundingCommand(
				id,
				request.FundingAnswer,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}
		
		[HttpPut("{id:int}/SetRecommendation", Name = "SetSignificantChangeRecommendation")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeRecommendation(
			int id,
			[FromBody] SetSignificantChangeRecommendationPublicCommand request)
		{
			var command = new SetSignificantChangeRecommendationCommand(
				id,
				request.Recommendation,
				request.RecommendationMoreInformation);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetHQTFConsideration", Name = "SetSignificantChangeHqtfConsideration")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeHqtfConsideration(
			int id,
			[FromBody] SetSignificantChangeHqtfConsiderationPublicCommand request)
		{
			var command = new SetSignificantChangeHqtfConsiderationCommand(
				id,
				request.HqtfConsiderationAnswer,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetFHARisksOrIssuesRaised", Name = "SetSignificantChangeFhaRisksOrIssuesRaised")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeFhaRisksOrIssuesRaised(
			int id,
			[FromBody] SetSignificantChangeFhaRisksOrIssuesRaisedPublicCommand request)
		{
			var command = new SetSignificantChangeFhaRisksOrIssuesRaisedCommand(
				id,
				request.FhaRisksOrIssuesRaised,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetAdmissionsVariation", Name = "SetSignificantChangeAdmissionsVariation")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeAdmissionsVariation(
			int id,
			[FromBody] SetSignificantChangeAdmissionVariationPublicCommand request)
		{
			var command = new SetSignificantChangeAdmissionVariationCommand(
				id,
				request.AdmissionsVariationRequired,
				request.AdmissionsVariationSupportingEvidenceSharepointLink,
				request.AdmissionsVariationLocalAuthoritySupportive,
				request.AdmissionsVariationPupilPlacePlanningSupportive,
				request.AdmissionsVariationAdmissionsTeamSupportive,
				request.AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation,
				request.AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation,
				request.AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetOfstedInspection", Name = "SetSignificantChangeOfstedInspection")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeOfstedInspection(
			int id,
			[FromBody] SetSignificantChangeOfstedInspectionPublicCommand request)
		{
			var command = new SetSignificantChangeOfstedInspectionCommand(
				id,
				request.InspectionDate,
				request.MeetsOfstedStandards,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationError => BadRequest(validationError.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/AdmissionsVariationRecommendation", Name = "SetSignificantChangeAdmissionsVariationRecommendation")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeAdmissionsVariationRecommendation(
			int id,
			[FromBody] SetSignificantChangeAdmissionsVariationRecommendationPublicCommand request)
		{
			var command = new SetSignificantChangeAdmissionsVariationRecommendationCommand(
				id,
				request.RecommendationAnswer);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SetClearance", Name = "SetSignificantChangeClearance")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeClearance(
			int id,
			[FromBody] SetSignificantChangeClearancePublicCommand request)
		{
			var command = new SetSignificantChangeClearanceCommand(
				id,
				request.RegionsGroupClearance,
				request.TrustRegulationClearance);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		[HttpPut("{id:int}/SpecialSchoolSatelliteConsiderations", Name = "SetSignificantChangeSpecialSchoolSatelliteConsiderations")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeSpecialSchoolSatelliteConsiderations(
			int id,
			[FromBody] SetSignificantChangeSpecialSchoolSatelliteConsiderationsPublicCommand request)
		{
			var command = new SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand(
				id,
				request.Answer,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		/// <summary>Updates the satellite site arrangement assessment.</summary>
		[HttpPut("{id:int}/SatelliteSiteArrangement", Name = "SetSignificantChangeSatelliteSiteArrangement")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeSatelliteSiteArrangement(
			int id,
			[FromBody] SetSignificantChangeSatelliteSiteArrangementPublicCommand request,
			CancellationToken cancellationToken)
		{
			var command = new SetSignificantChangeSatelliteSiteArrangementCommand(
				id,
				request.Answer,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command, cancellationToken);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		/// <summary>Updates mainstream school satellite considerations for a significant change project.</summary>
		[HttpPut("{id:int}/MainstreamSchoolSatelliteConsiderations", Name = "SetSignificantChangeMainstreamSchoolSatelliteConsiderations")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeMainstreamSchoolSatelliteConsiderations(
			int id,
			[FromBody] SetSignificantChangeMainstreamSchoolSatelliteConsiderationsPublicCommand request,
			CancellationToken cancellationToken)
		{
			var command = new SetSignificantChangeMainstreamSchoolSatelliteConsiderationsCommand(
				id,
				request.Answer,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command, cancellationToken);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		/// <summary>Updates specialist base considerations for a significant change project.</summary>
		[HttpPut("{id:int}/SpecialistBaseConsiderations", Name = "SetSignificantChangeSpecialistBaseConsiderations")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeSpecialistBaseConsiderations(
			int id,
			[FromBody] SetSignificantChangeSpecialistBaseConsiderationsPublicCommand request,
			CancellationToken cancellationToken)
		{
			var command = new SetSignificantChangeSpecialistBaseConsiderationsCommand(
				id,
				request.Answer,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command, cancellationToken);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		/// <summary>Updates trust experience and governance for a significant change project.</summary>
		[HttpPut("{id:int}/TrustExperienceAndGovernance", Name = "SetSignificantChangeTrustExperienceAndGovernance")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeTrustExperienceAndGovernance(
			int id,
			[FromBody] SetSignificantChangeTrustExperienceAndGovernancePublicCommand request,
			CancellationToken cancellationToken)
		{
			var command = new SetSignificantChangeTrustExperienceAndGovernanceCommand(
				id,
				request.Answer,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command, cancellationToken);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		/// <summary>Updates whether the proposal conflicts with a Local SEN Reform Plan for a significant change project.</summary>
		[HttpPut("{id:int}/LocalSenPlans", Name = "SetSignificantChangeLocalSenPlans")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeLocalSenPlans(
			int id,
			[FromBody] SetSignificantChangeLocalSenPlansPublicCommand request,
			CancellationToken cancellationToken)
		{
			var command = new SetSignificantChangeLocalSenPlansCommand(
				id,
				request.Answer,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command, cancellationToken);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		/// <summary>Updates whether the proposal is likely to improve the standard, quality and range of SEN provision for a significant change project.</summary>
		[HttpPut("{id:int}/ImpactOnSenProvision", Name = "SetSignificantChangeImpactOnSenProvision")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeImpactOnSenProvision(
			int id,
			[FromBody] SetSignificantChangeImpactOnSenProvisionPublicCommand request,
			CancellationToken cancellationToken)
		{
			var command = new SetSignificantChangeImpactOnSenProvisionCommand(
				id,
				request.Answer,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command, cancellationToken);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}

		/// <summary>Updates whether there are existing academy performance concerns that would make it a risk to increase SEN pupil places for a significant change project.</summary>
		[HttpPut("{id:int}/AcademyPerformanceConcerns", Name = "SetSignificantChangeAcademyPerformanceConcerns")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeAcademyPerformanceConcerns(
			int id,
			[FromBody] SetSignificantChangeAcademyPerformanceConcernsPublicCommand request,
			CancellationToken cancellationToken)
		{
			var command = new SetSignificantChangeAcademyPerformanceConcernsCommand(
				id,
				request.Answer,
				request.AdditionalInformation,
				request.SupportingEvidenceSharepointLink);

			CommandResult result = await _mediator.Send(command, cancellationToken);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}
	}
}
