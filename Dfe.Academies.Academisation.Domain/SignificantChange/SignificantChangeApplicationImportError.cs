namespace Dfe.Academies.Academisation.Domain.SignificantChange;

public record SignificantChangeApplicationImportError(
	string PropertyName,
	string ErrorCode,
	string ErrorMessage,
	string? ExpectedConstraint = null,
	int? ActualLength = null);
