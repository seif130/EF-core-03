using EF_Core_02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_02
{
    internal class AppDbContext : DbContext
    {


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EFCore03;Trusted_Connection=True; TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {



            modelBuilder.ApplyConfiguration(new Configrations.BadgeConfigration());
            modelBuilder.ApplyConfiguration(new Configrations.EventConfiguration());
            modelBuilder.ApplyConfiguration(new Configrations.RegistrationConfiguration());
         

        }

        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Orginzer> Orginzers { get; set; }

        public DbSet<Registration> Registrations { get; set; }

        public DbSet<Profile> Profiles { get; set; }

        
    }
}
