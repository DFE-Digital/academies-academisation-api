using System.Collections;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.Service.Commands.SignificantChange;

namespace Dfe.Academies.Academisation.Service.SignificantChange;

internal static class SignificantChangeApplicationImportDiagnostics
{
	private static readonly Dictionary<string, PropertyInfo> TrustApplicationProperties =
		typeof(SignificantChangeTrustApplication)
			.GetProperties(BindingFlags.Instance | BindingFlags.Public)
			.ToDictionary(property => property.Name, StringComparer.Ordinal);

	internal static string BuildRecoveryPayload(
		CreateSignificantProjectCommand command,
		SignificantChangeTrustApplication sourceApplication,
		IReadOnlyCollection<SignificantChangeApplicationImportGroupOutcome> groupOutcomes)
	{
		Dictionary<string, Dictionary<string, string?>> failedGroups = new(StringComparer.Ordinal);
		foreach (string groupId in groupOutcomes
			         .Where(outcome => outcome.Status == SignificantChangeApplicationImportGroupStatus.Failed)
			         .Select(groupOutcome => groupOutcome.GroupId))
		{
			SignificantChangeApplicationImportGroupDefinition? groupDefinition =
				SignificantChangeApplicationImportGroups.Definitions.FirstOrDefault(definition => definition.Id == groupId);
			if (groupDefinition is null)
			{
				continue;
			}

			failedGroups[groupId] = BuildGroupSnapshot(sourceApplication, groupDefinition.PropertyNames);
		}

		var payload = new
		{
			applicationId = command.ApplicationId,
			applicationReference = command.ApplicationReference,
			sourceMessageId = command.SourceMessageId,
			sourceMessageSchemaVersion = command.SourceMessageSchemaVersion,
			groupOutcomes = groupOutcomes
				.Select(outcome => new
				{
					groupId = outcome.GroupId,
					status = outcome.Status.ToString()
				})
				.ToArray(),
			failedGroups
		};

		return JsonSerializer.Serialize(payload);
	}

	internal static IReadOnlyDictionary<string, SignificantChangeApplicationImportGroupStatus> ReadGroupStatuses(
		string? recoveryPayloadJson)
	{
		if (string.IsNullOrWhiteSpace(recoveryPayloadJson))
		{
			return new Dictionary<string, SignificantChangeApplicationImportGroupStatus>(StringComparer.Ordinal);
		}

		try
		{
			using JsonDocument document = JsonDocument.Parse(recoveryPayloadJson);
			if (!document.RootElement.TryGetProperty("groupOutcomes", out JsonElement groupOutcomesElement)
			    || groupOutcomesElement.ValueKind != JsonValueKind.Array)
			{
				return new Dictionary<string, SignificantChangeApplicationImportGroupStatus>(StringComparer.Ordinal);
			}

			Dictionary<string, SignificantChangeApplicationImportGroupStatus> statuses = new(StringComparer.Ordinal);
			foreach (JsonElement element in groupOutcomesElement.EnumerateArray())
			{
				if (!element.TryGetProperty("groupId", out JsonElement groupIdElement)
				    || groupIdElement.ValueKind != JsonValueKind.String)
				{
					continue;
				}

				if (!element.TryGetProperty("status", out JsonElement statusElement)
				    || statusElement.ValueKind != JsonValueKind.String)
				{
					continue;
				}

				string? groupId = groupIdElement.GetString();
				string? statusText = statusElement.GetString();
				if (string.IsNullOrWhiteSpace(groupId)
				    || string.IsNullOrWhiteSpace(statusText)
				    || !Enum.TryParse(statusText, ignoreCase: true, out SignificantChangeApplicationImportGroupStatus status))
				{
					continue;
				}

				statuses[groupId] = status;
			}

			return statuses;
		}
		catch (JsonException)
		{
			return new Dictionary<string, SignificantChangeApplicationImportGroupStatus>(StringComparer.Ordinal);
		}
	}

	private static Dictionary<string, string?> BuildGroupSnapshot(
		SignificantChangeTrustApplication sourceApplication,
		IReadOnlyList<string> propertyNames)
	{
		Dictionary<string, string?> snapshot = new(StringComparer.Ordinal);

		foreach (string propertyName in propertyNames)
		{
			if (!TrustApplicationProperties.TryGetValue(propertyName, out PropertyInfo? property))
			{
				continue;
			}

			object? value = property.GetValue(sourceApplication);
			snapshot[propertyName] = ConvertValueToSnapshot(value);
		}

		return snapshot;
	}

	private static string? ConvertValueToSnapshot(object? value)
	{
		if (value is null)
		{
			return null;
		}

		if (value is string text)
		{
			return text;
		}

		if (value is IEnumerable enumerable and not string)
		{
			List<string> values = enumerable
				.Cast<object?>()
				.Where(item => item is not null)
				.Select(item => item!.ToString()!)
				.Where(item => !string.IsNullOrWhiteSpace(item))
				.ToList();

			return values.Count == 0 ? null : string.Join(", ", values);
		}

		return value.ToString();
	}
}
