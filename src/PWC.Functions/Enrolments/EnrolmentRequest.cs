namespace PWC.Functions.Enrolments;

public sealed record EnrolmentRequest(
    string? EnrolmentId,
    string? StudentId,
    string? FirstName,
    string? LastName,
    string? Email,
    string? CourseCode,
    string? Campus,
    DateOnly? StartDate,
    decimal? TuitionFee,
    string? Term,
    List<string>? Services);