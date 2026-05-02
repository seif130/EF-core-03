using EF_Core_02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_02.Configrations
{
    internal class BadgeConfigration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Badge> builder)
        {
         builder.HasIndex(b => b.BadgeNumber).IsUnique();

            builder.HasOne(b => b.Attendee)
                .WithOne(a => a.Badge)
                .HasForeignKey<Badge>(b => b.AttendeeId)
                .OnDelete(DeleteBehavior.Cascade);



        }   
    }
}
