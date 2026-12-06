
namespace Mala3bi.Core.Common
{
    public enum ErrorCode
    {
        FieldNotFound,
        InvalidSlot,
        TooManySlots,
        TooManyActiveBookings,
        SlotAlreadyBooked,
        BookingNotFound,
        CancellationTooLate,
        AlreadyCancelled
    }

    public class Result<T>
    {
        public T? Value { get; }
        public ErrorCode? Error { get; }
        public bool IsSuccess => Error is null;

        private Result(T? value, ErrorCode? error)
        {
            Value = value;
            Error = error;
        }


        public static Result<T> Success(T value) => new(value, null);
        public static Result<T> Fail(ErrorCode error) => new(default, error);



    }
}
