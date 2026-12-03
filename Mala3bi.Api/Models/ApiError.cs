namespace Mala3bi.Api.Models;

public record ApiError(int Status, string Code, string Detail)
{
    public static ApiError InvalidDate() =>
        new(400, "InvalidDate", "Date must be yyyy-MM-dd, from today up to 14 days ahead.");

    public static ApiError FieldNotFound() =>
        new(404, "FieldNotFound", "Field not found.");
}