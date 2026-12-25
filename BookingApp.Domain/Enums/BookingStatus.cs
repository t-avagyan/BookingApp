namespace BookingApp.Domain.Enums
{
    public enum BookingStatus
    {
        NoShow,
        Pending = 0,
        Confirmed = 1,
        Cancelled = 2,
        Completed = 3
    }
}
