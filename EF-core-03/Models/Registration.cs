namespace EF_Core_02.Models
{
    public class Registration
    {

        public int EventId { get; set; }

        public Event Event { get; set; }

        public int AttendeeId { get; set; }

        public Attendee Attendee { get; set; }

        public string Notes { get; set; }

        public DateTime RegistrationDate { get; set; }
    }
}