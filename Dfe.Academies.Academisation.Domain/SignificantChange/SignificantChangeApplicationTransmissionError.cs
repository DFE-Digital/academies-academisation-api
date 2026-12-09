namespace Dfe.Academies.Academisation.Domain.SignificantChange;

public record SignificantChangeApplicationTransmissionError(
	string PropertyName,
	string ErrorCode,
	string ErrorMessage,
	string? ExpectedConstraint = null,
	int? ActualLength = null);
