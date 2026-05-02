using EF_Core_02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_02.Configrations
{
    internal class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Registration> builder)
        {
            builder.Property(r => r.Notes)
                .HasMaxLength(500);

            builder.Property(r => r.RegistrationDate)
                .IsRequired();

           builder.HasKey(r => new { r.EventId, r.AttendeeId });

            builder.HasOne(r => r.Event)
                .WithMany(e => e.Registrations)
                .HasForeignKey(r => r.EventId);

            builder.HasOne(r => r.Attendee)
                .WithMany(a => a.registrations)
                .HasForeignKey(r => r.AttendeeId);             

        }
    }
}