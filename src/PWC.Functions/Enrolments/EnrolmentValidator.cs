using System.Text.RegularExpressions;

namespace PWC.Functions.Enrolments;

public static class EnrolmentValidator
{
    public const int MaxStartDateDaysAhead = 180;                                        // ①
    public const decimal MaxTuitionFee = 5000m;

    private static readonly HashSet<string> AllowedCampuses = ["BRU", "ANT", "GNT"];     // ②
    private static readonly HashSet<string> AllowedServices = ["lms", "timetable", "library"];

    public static List<string> Validate(EnrolmentRequest request, DateOnly today)        // ③
    {
        List<string> errors = [];                                                         // ④

        if (!Matches(request.EnrolmentId, @"^ENR-[0-9]{6}\z"))                            // ⑤
        {
            errors.Add("enrolmentId must be ENR- followed by 6 digits, e.g. ENR-000123.");
        }

        if (!Matches(request.StudentId, @"^S[0-9]{6}\z"))
        {
            errors.Add("studentId must be S followed by 6 digits, e.g. S123456.");
        }

        if (string.IsNullOrWhiteSpace(request.FirstName))                                 // ⑥
        {
            errors.Add("firstName is required.");
        }

        if (string.IsNullOrWhiteSpace(request.LastName))
        {
            errors.Add("lastName is required.");
        }

        if (!LooksLikeEmail(request.Email))
        {
            errors.Add("email must be an email address.");
        }

        if (!Matches(request.CourseCode, @"^[A-Z]{3}[0-9]{3}\z"))
        {
            errors.Add("courseCode must be 3 capital letters followed by 3 digits, e.g. INF101.");
        }

        if (request.Campus is null || !AllowedCampuses.Contains(request.Campus))           // ⑦
        {
            errors.Add("campus must be one of BRU, ANT, GNT.");
        }

        if (request.StartDate is null)                                                    // ⑧
        {
            errors.Add("startDate is required, as an ISO 8601 date such as 2027-02-08.");
        }
        else if (request.StartDate.Value < today)
        {
            errors.Add("startDate must be today or in the future.");
        }
        else if (request.StartDate.Value > today.AddDays(MaxStartDateDaysAhead))
        {
            errors.Add($"startDate must be at most {MaxStartDateDaysAhead} days ahead.");
        }

        if (request.TuitionFee is null)
        {
            errors.Add("tuitionFee is required.");
        }
        else if (request.TuitionFee.Value <= 0 || request.TuitionFee.Value > MaxTuitionFee)
        {
            errors.Add($"tuitionFee must be greater than 0 and at most {MaxTuitionFee}.");
        }

        if (!Matches(request.Term, @"^[0-9]{4}-S[12]\z"))
        {
            errors.Add("term must be a year, a dash and S1 or S2, e.g. 2027-S1.");
        }

        ValidateServices(request.Services, errors);                                       // ⑨

        return errors;
    }

    private static void ValidateServices(List<string>? services, List<string> errors)
    {
        if (services is null || services.Count == 0)
        {
            errors.Add("services must contain at least one of lms, timetable, library.");
            return;
        }

        bool hasUnknown = false;
        bool hasDuplicate = false;
        HashSet<string> seen = [];

        foreach (string? service in services)
        {
            if (service is null || !AllowedServices.Contains(service))
            {
                hasUnknown = true;
            }
            else if (!seen.Add(service))                                                  // ⑩
            {
                hasDuplicate = true;
            }
        }

        if (hasUnknown)
        {
            errors.Add("services may only contain lms, timetable or library, in lower case.");
        }

        if (hasDuplicate)
        {
            errors.Add("services must not contain the same service twice.");
        }
    }

    private static bool Matches(string? value, string pattern) =>                         // ⑪
        value is not null && Regex.IsMatch(value, pattern);

    private static bool LooksLikeEmail(string? value)                                     // ⑫
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        int at = value.IndexOf('@');
        return at > 0
            && at == value.LastIndexOf('@')
            && at < value.Length - 1
            && !value.Contains(' ');
    }
}