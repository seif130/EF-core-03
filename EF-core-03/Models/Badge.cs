namespace EF_Core_02.Models
{
    public class Badge
    {

        public int BadgeId { get; set; }
        public string BadgeNumber { get; set; }
        public string Description { get; set; }
  
        public Attendee Attendee { get; set; }
        public int AttendeeId { get; set; }
    }
}
