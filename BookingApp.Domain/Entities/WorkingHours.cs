using BookingApp.Domain.Common;

namespace BookingApp.Domain.Entities
{
    public class WorkingHours : BaseEntity
    {
        public Guid StaffId {  get; set; }
        public Staff? Staff{  get; set; }
        public DayOfWeek DayOfWeek{ get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
}
