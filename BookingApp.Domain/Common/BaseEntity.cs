namespace BookingApp.Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;
    }
}
