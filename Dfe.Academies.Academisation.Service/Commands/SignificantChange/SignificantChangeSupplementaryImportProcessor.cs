using System.Linq;
using System.Reflection;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.Service.Mappers.SignificantChange;
using Dfe.Academies.Academisation.Service.SignificantChange;

namespace Dfe.Academies.Academisation.Service.Commands.SignificantChange;

internal static class SignificantChangeSupplementaryImportProcessor
{
	private static readonly Dictionary<string, PropertyInfo> TrustApplicationProperties =
		typeof(SignificantChangeTrustApplication)
			.GetProperties(BindingFlags.Instance | BindingFlags.Public)
			.ToDictionary(property => property.Name, StringComparer.Ordinal);

	internal static SignificantChangeSupplementaryImportResult Apply(
		CreateSignificantProjectCommand command,
		SignificantChangeTrustApplication targetApplication,
		IReadOnlyDictionary<string, SignificantChangeApplicationImportGroupStatus>? previousGroupStatuses = null,
		IReadOnlyCollection<SignificantChangeApplicationImportError>? additionalErrors = null)
	{
		SignificantChangeTrustApplication sourceApplication = command.MapSignificantChangeTrustApplication();
		SupplementaryImportValidationResult validationResult = SignificantChangeSupplementaryImportValidator.Validate(command);
		List<SignificantChangeApplicationImportError> validationErrors = new(validationResult.Errors);
		if (additionalErrors is not null)
		{
			validationErrors.AddRange(additionalErrors);
		}

		Dictionary<string, List<SignificantChangeApplicationImportError>> groupedErrors =
			GroupIssuesByGroup(validationErrors);
		Dictionary<string, List<SignificantChangeApplicationImportError>> groupedWarnings =
			GroupIssuesByGroup(validationResult.Warnings);

		List<SignificantChangeApplicationImportGroupOutcome> outcomes = [];
		foreach (SignificantChangeApplicationImportGroupDefinition group in SignificantChangeApplicationImportGroups.Definitions)
		{
			if (previousGroupStatuses is not null
				&& previousGroupStatuses.TryGetValue(group.Id, out SignificantChangeApplicationImportGroupStatus previousStatus)
				&& previousStatus == SignificantChangeApplicationImportGroupStatus.Succeeded
				&& IsGroupApplicable(targetApplication, group.PropertyNames))
			{
				outcomes.Add(new SignificantChangeApplicationImportGroupOutcome(
					group.Id,
					SignificantChangeApplicationImportGroupStatus.Succeeded,
					[],
					[]));
				continue;
			}

			if (!IsGroupApplicable(sourceApplication, group.PropertyNames))
			{
				outcomes.Add(new SignificantChangeApplicationImportGroupOutcome(
					group.Id,
					SignificantChangeApplicationImportGroupStatus.NotApplicable,
					[],
					[]));
				continue;
			}

			List<SignificantChangeApplicationImportError> groupErrors =
				groupedErrors.TryGetValue(group.Id, out List<SignificantChangeApplicationImportError>? errors)
					? errors
					: [];
			List<SignificantChangeApplicationImportError> groupWarnings =
				groupedWarnings.TryGetValue(group.Id, out List<SignificantChangeApplicationImportError>? warnings)
					? warnings
					: [];

			if (groupErrors.Count > 0)
			{
				outcomes.Add(new SignificantChangeApplicationImportGroupOutcome(
					group.Id,
					SignificantChangeApplicationImportGroupStatus.Failed,
					groupErrors,
					groupWarnings));
				continue;
			}

			CopyGroupProperties(sourceApplication, targetApplication, group.PropertyNames);
			outcomes.Add(new SignificantChangeApplicationImportGroupOutcome(
				group.Id,
				SignificantChangeApplicationImportGroupStatus.Succeeded,
				[],
				groupWarnings));
		}

		SignificantChangeApplicationImportStatus overallStatus = DeriveOverallStatus(outcomes);
		List<SignificantChangeApplicationImportError> issues =
			[.. validationErrors, .. validationResult.Warnings];

		return new SignificantChangeSupplementaryImportResult(overallStatus, outcomes, issues);
	}

	private static Dictionary<string, List<SignificantChangeApplicationImportError>> GroupIssuesByGroup(
		IReadOnlyList<SignificantChangeApplicationImportError> issues)
	{
		Dictionary<string, List<SignificantChangeApplicationImportError>> groupedIssues = new(StringComparer.Ordinal);

		foreach (SignificantChangeApplicationImportError issue in issues)
		{
			string? groupId = SignificantChangeApplicationImportGroups.ResolveGroupId(issue.PropertyName);
			if (groupId is null)
			{
				continue;
			}

			if (!groupedIssues.TryGetValue(groupId, out List<SignificantChangeApplicationImportError>? groupIssues))
			{
				groupIssues = [];
				groupedIssues[groupId] = groupIssues;
			}

			groupIssues.Add(issue);
		}

		return groupedIssues;
	}

	private static SignificantChangeApplicationImportStatus DeriveOverallStatus(
		IReadOnlyCollection<SignificantChangeApplicationImportGroupOutcome> outcomes)
	{
		List<SignificantChangeApplicationImportGroupOutcome> applicableOutcomes = outcomes
			.Where(outcome => outcome.Status != SignificantChangeApplicationImportGroupStatus.NotApplicable)
			.ToList();

		if (applicableOutcomes.Count == 0)
		{
			return SignificantChangeApplicationImportStatus.NotAttempted;
		}

		int succeededCount = applicableOutcomes.Count(outcome => outcome.Status == SignificantChangeApplicationImportGroupStatus.Succeeded);
		int failedCount = applicableOutcomes.Count(outcome => outcome.Status == SignificantChangeApplicationImportGroupStatus.Failed);

		if (failedCount == 0 && succeededCount > 0)
		{
			return SignificantChangeApplicationImportStatus.Succeeded;
		}

		if (succeededCount > 0 && failedCount > 0)
		{
			return SignificantChangeApplicationImportStatus.PartiallySucceeded;
		}

		if (failedCount > 0)
		{
			return SignificantChangeApplicationImportStatus.Failed;
		}

		return SignificantChangeApplicationImportStatus.NotAttempted;
	}

	private static bool IsGroupApplicable(
		SignificantChangeTrustApplication application,
		IReadOnlyList<string> propertyNames)
	{
		foreach (string propertyName in propertyNames)
		{
			if (!TrustApplicationProperties.TryGetValue(propertyName, out PropertyInfo? property))
			{
				continue;
			}

			object? value = property.GetValue(application);
			if (HasValue(value))
			{
				return true;
			}
		}

		return false;
	}

	private static bool HasValue(object? value)
	{
		return value switch
		{
			null => false,
			string text => !string.IsNullOrWhiteSpace(text),
			_ => true
		};
	}

	private static void CopyGroupProperties(
		SignificantChangeTrustApplication source,
		SignificantChangeTrustApplication target,
		IReadOnlyList<string> propertyNames)
	{
		foreach (string propertyName in propertyNames)
		{
			if (!TrustApplicationProperties.TryGetValue(propertyName, out PropertyInfo? property))
			{
				continue;
			}

			object? sourceValue = property.GetValue(source);
			property.SetValue(target, sourceValue);
		}
	}
}
