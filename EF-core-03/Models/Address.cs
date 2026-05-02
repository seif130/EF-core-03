using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EF_Core_02.Models
{
    [Owned]
    public class Address
    {
        [MaxLength]
        public string Street { get; set; }

        [MaxLength(100)]
        public string City { get; set; }

        [MaxLength(100)]
        public string Country { get; set; }

        [MaxLength(20)]
        public string PostalCode { get; set; }

    }
}

