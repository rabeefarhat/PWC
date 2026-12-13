using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace PWC.Functions.Enrolments;

public sealed class ValidateEnrolment
{
    [Function("ValidateEnrolment")]                                                       // ①
    public async Task<IActionResult> Run(                                                 // ②
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "enrolments/validate")] HttpRequest req)
    {
        if (!req.HasJsonContentType())                                                    // ③
        {
            return new ObjectResult(Invalid("Content-Type must be application/json."))
            {
                StatusCode = StatusCodes.Status415UnsupportedMediaType
            };
        }

        EnrolmentRequest? request;                                                        // ④
        try
        {
            request = await req.ReadFromJsonAsync<EnrolmentRequest>();                    // ⑤
        }
        catch (JsonException ex)                                                          // ⑥
        {
            return new BadRequestObjectResult(Invalid(
                $"The body is not valid enrolment JSON (problem at {ex.Path ?? "$"}). " +
                "Check the syntax and the value types: dates like 2027-02-08, tuitionFee as a number, services as a list."));
        }

        if (request is null)                                                              // ⑦
        {
            return new BadRequestObjectResult(Invalid("The body must be a JSON object, not null."));
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);                               // ⑧
        List<string> errors = EnrolmentValidator.Validate(request, today);

        if (errors.Count > 0)                                                             // ⑨
        {
            return new BadRequestObjectResult(new EnrolmentValidationResponse(false, errors));
        }

        return new OkObjectResult(new EnrolmentValidationResponse(true, []));             // ⑩
    }

    private static EnrolmentValidationResponse Invalid(string error) => new(false, [error]); // ⑪
}