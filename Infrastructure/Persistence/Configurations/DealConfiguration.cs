using Domain.Deals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations
{
    public class DealConfiguration : IEntityTypeConfiguration<Deal>
    {
        public void Configure(EntityTypeBuilder<Deal> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .IsRequired();

            builder.Property(x => x.Amount);

            builder.Property(x => x.Stage);

            builder.Property(x => x.CustomerId)
                .IsRequired();

            builder.Property(x => x.CreatedAt);

            builder.Property(x => x.AssignedUserId);

            builder.Ignore(x => x.Notes);
            builder.OwnsMany<Note>("_notes", b =>
            {
                b.WithOwner().HasForeignKey("DealId");

                b.HasKey(x => x.Id);

                b.Property(x => x.Text).IsRequired();
                b.Property(x => x.CreatedAt);
                b.Property(x => x.CreatedByUserId);
            });

        }
    }
}
