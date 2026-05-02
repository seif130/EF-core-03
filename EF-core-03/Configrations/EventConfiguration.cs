using EF_Core_02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_02.Configrations
{
    internal class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Event> builder)
        {

            builder.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasOne (e => e.ParentEvent)
                .WithMany(e => e.Sessions)
                .HasForeignKey(e => e.ParentEventId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Orginzer)
                .WithMany(o => o.Events)
                .HasForeignKey(e => e.OrginzerId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
