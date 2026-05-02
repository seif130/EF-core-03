using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_02.Models
{
    public class Orginzer
    {
        public int OrginzerId { get; set; }

        public string Name { get; set; }

        public string CompanyName { get; set; }

        public bool isVerified { get; set; }

        
        public Profile Profile { get; set; }= default!;

        public ICollection<Event> Events { get; set; } = new List<Event>();
    } 
}
