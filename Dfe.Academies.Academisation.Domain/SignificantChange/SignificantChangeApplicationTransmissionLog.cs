using System.Text.Json;
using Dfe.Academies.Academisation.Domain.SeedWork;

namespace Dfe.Academies.Academisation.Domain.SignificantChange;

public class SignificantChangeApplicationTransmissionLog : Entity, IAggregateRoot
{
	private SignificantChangeApplicationTransmissionLog()
	{
	}

	private SignificantChangeApplicationTransmissionLog(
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
		Status = SignificantChangeApplicationTransmissionStatus.Received;
	}

	public string ApplicationId { get; private set; } = string.Empty;
	public string ApplicationReference { get; private set; } = string.Empty;
	public string? ServiceBusMessageId { get; private set; }
	public string? MessageSchemaVersion { get; private set; }
	public int? SignificantChangeProjectId { get; private set; }
	public int AttemptNumber { get; private set; }
	public SignificantChangeApplicationTransmissionStatus Status { get; private set; }
	public DateTime ReceivedAt { get; private set; }
	public DateTime? CompletedAt { get; private set; }
	public string? ValidationErrorsJson { get; private set; }
	public string? RecoveryPayloadJson { get; private set; }

	public static SignificantChangeApplicationTransmissionLog CreateReceived(
		string applicationId,
		string applicationReference,
		string? serviceBusMessageId,
		string? messageSchemaVersion,
		int attemptNumber,
		DateTime receivedAt)
	{
		return new SignificantChangeApplicationTransmissionLog(
			applicationId,
			applicationReference,
			serviceBusMessageId,
			messageSchemaVersion,
			attemptNumber,
			receivedAt);
	}

	public void MarkSucceeded(int projectId, DateTime completedAt)
	{
		SignificantChangeProjectId = projectId;
		Status = SignificantChangeApplicationTransmissionStatus.Succeeded;
		CompletedAt = completedAt;
		ValidationErrorsJson = null;
		RecoveryPayloadJson = null;
	}

	public void MarkSucceededWithWarnings(
		int projectId,
		IReadOnlyCollection<SignificantChangeApplicationTransmissionError> errors,
		string recoveryPayloadJson,
		DateTime completedAt)
	{
		SignificantChangeProjectId = projectId;
		Status = SignificantChangeApplicationTransmissionStatus.SucceededWithWarnings;
		CompletedAt = completedAt;
		ValidationErrorsJson = JsonSerializer.Serialize(errors);
		RecoveryPayloadJson = recoveryPayloadJson;
	}

	public void MarkFailed(
		IReadOnlyCollection<SignificantChangeApplicationTransmissionError> errors,
		string? recoveryPayloadJson,
		DateTime completedAt)
	{
		Status = SignificantChangeApplicationTransmissionStatus.Failed;
		CompletedAt = completedAt;
		ValidationErrorsJson = JsonSerializer.Serialize(errors);
		RecoveryPayloadJson = recoveryPayloadJson;
	}
}
