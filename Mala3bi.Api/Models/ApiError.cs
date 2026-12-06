namespace Mala3bi.Api.Models;

public record ApiError(int Status, string Code, string Detail)
{
    public static ApiError InvalidDate() =>
        new(400, "InvalidDate", "Date must be yyyy-MM-dd, from today up to 14 days ahead.");

    public static ApiError FieldNotFound() =>
        new(404, "FieldNotFound", "Field not found.");


    //---------------------------------------------------------------------------
    //---------------------------------------------------------------------------
    //---------------------------------------------------------------------------

    //                        API ERROR  :    Google  Tokens
    //---------------------------------------------------------------------------
    //---------------------------------------------------------------------------
    //---------------------------------------------------------------------------


    public static ApiError MissingToken() =>
        new(400, "MissingToken", "IdToken is required");

    public static ApiError InvalidGoogleToken() =>
        new(401, "InvalidGoogleToken", "The Google Token is invalid or expired");

    public static ApiError InvalidToken() =>
        new(401, "InvalidToken", "The access token is invalid");



    //---------------------------------------------------------------------------
    //---------------------------------------------------------------------------
    //---------------------------------------------------------------------------

    //                        API ERROR   :    BOOKING 
    //---------------------------------------------------------------------------
    //---------------------------------------------------------------------------
    //---------------------------------------------------------------------------
    public static ApiError InvalidSlot() =>
       new(400, "InvalidSlot", "This time is not a valid slot for this field.");

    public static ApiError TooManySlots() =>
        new(400, "TooManySlots", "Slots must be between 1 and the field's maximum.");

    public static ApiError TooManyActiveBookings() =>
        new(400, "TooManyActiveBookings", "You already have the maximum number of upcoming bookings.");

    public static ApiError SlotAlreadyBooked() =>
        new(409, "SlotAlreadyBooked", "This time was just booked by someone else.");

    public static ApiError BookingNotFound() =>
        new(404, "BookingNotFound", "Booking not found.");

    public static ApiError CancellationTooLate() =>
        new(409, "CancellationTooLate", "Cancellation is allowed only until 2 hours before the start.");

    public static ApiError AlreadyCancelled() =>
        new(409, "AlreadyCancelled", "This booking is already cancelled.");

    public static ApiError InvalidScope() =>
        new(400, "InvalidScope", "Scope must be 'upcoming' or 'past'.");
}