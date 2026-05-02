using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_02.Models
{
    public class Profile
    {
        public int ProfileId { get; set; }
        public string Biography { get; set; }
        public string Website { get; set; }
        public string LogoPath { get; set; }
        public Orginzer Orginzer { get; set; } = default!;
        public int OrginzerId { get; set; }
    }
}
