using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_02.Models
{
    [Table("Attendeess")]
    public class Attendee
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public string FullName { get; set; }
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }
        public Address HomeAddress { get; set; }
        public Badge Badge { get; set; }
        public List<Registration> registrations { get; set; }

    }
}
