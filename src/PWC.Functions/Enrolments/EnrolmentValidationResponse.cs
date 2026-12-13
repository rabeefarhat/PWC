namespace PWC.Functions.Enrolments;

public sealed record EnrolmentValidationResponse(bool Valid, List<string> Errors);