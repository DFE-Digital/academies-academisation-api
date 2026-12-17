using System.Text.Json;
using Dfe.Academies.Academisation.Domain.SeedWork;

namespace Dfe.Academies.Academisation.Domain.SignificantChange;

public class SignificantChangeApplicationImportLog : Entity, IAggregateRoot
{
	private SignificantChangeApplicationImportLog()
	{
	}

	private SignificantChangeApplicationImportLog(
		string applicationId,
		string applicationReference,
		string? serviceBusMessageId,
		string? messageSchemaVersion,
		int attemptNumber,
		DateTime receivedAt)
	{
		ApplicationId = applicationId;
		ApplicationReference = applicationReference;
		ServiceBusMessageId = serviceBusMessageId;
		MessageSchemaVersion = messageSchemaVersion;
		AttemptNumber = attemptNumber;
		ReceivedAt = receivedAt;
		Status = SignificantChangeApplicationImportLogStatus.Received;
	}

	public string ApplicationId { get; private set; } = string.Empty;
	public string ApplicationReference { get; private set; } = string.Empty;
	public string? ServiceBusMessageId { get; private set; }
	public string? MessageSchemaVersion { get; private set; }
	public int? SignificantChangeProjectId { get; private set; }
	public int AttemptNumber { get; private set; }
	public SignificantChangeApplicationImportLogStatus Status { get; private set; }
	public DateTime ReceivedAt { get; private set; }
	public DateTime? CompletedAt { get; private set; }
	public string? ValidationErrorsJson { get; private set; }
	public string? RecoveryPayloadJson { get; private set; }

	public static SignificantChangeApplicationImportLog CreateReceived(
		string applicationId,
		string applicationReference,
		string? serviceBusMessageId,
		string? messageSchemaVersion,
		int attemptNumber,
		DateTime receivedAt)
	{
		return new SignificantChangeApplicationImportLog(
			applicationId,
			applicationReference,
			serviceBusMessageId,
			messageSchemaVersion,
			attemptNumber,
			receivedAt);
	}

	public void MarkSucceeded(int projectId, DateTime completedAt, string? recoveryPayloadJson = null)
	{
		SignificantChangeProjectId = projectId;
		Status = SignificantChangeApplicationImportLogStatus.Succeeded;
		CompletedAt = completedAt;
		ValidationErrorsJson = null;
		RecoveryPayloadJson = recoveryPayloadJson;
	}

	public void MarkSucceededWithWarnings(
		int projectId,
		IReadOnlyCollection<SignificantChangeApplicationImportError> errors,
		string recoveryPayloadJson,
		DateTime completedAt)
	{
		SignificantChangeProjectId = projectId;
		Status = SignificantChangeApplicationImportLogStatus.SucceededWithWarnings;
		CompletedAt = completedAt;
		ValidationErrorsJson = JsonSerializer.Serialize(errors);
		RecoveryPayloadJson = recoveryPayloadJson;
	}

	public void MarkFailed(
		IReadOnlyCollection<SignificantChangeApplicationImportError> errors,
		string? recoveryPayloadJson,
		DateTime completedAt)
	{
		Status = SignificantChangeApplicationImportLogStatus.Failed;
		CompletedAt = completedAt;
		ValidationErrorsJson = JsonSerializer.Serialize(errors);
		RecoveryPayloadJson = recoveryPayloadJson;
	}
}
