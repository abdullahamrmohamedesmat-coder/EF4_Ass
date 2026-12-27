using EF4.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF4.Data.Configurations
{
    public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.ToTable("Badges");
            builder.HasKey(b => b.Id);

            builder.Property(b => b.BadgeNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(b => b.IssuedDate).IsRequired();
            builder.Property(b => b.Tier).IsRequired();

            builder.HasIndex(b => new { b.AttendeeId, b.BadgeNumber }).IsUnique();

            builder.HasOne(b => b.Attendee)
                .WithOne(a => a.Badge)
                .HasForeignKey<Badge>(b => b.AttendeeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
