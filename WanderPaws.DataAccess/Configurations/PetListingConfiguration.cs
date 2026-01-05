using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WanderPaws.Domain.Entities;

namespace WanderPaws.DataAccess.Configurations
{
    public class PetListingConfiguration : BaseActiveEntityConfiguration<PetListing>
    {
        public override void ConfigureRules(EntityTypeBuilder<PetListing> builder)
        {
            builder.Property(x => x.TypeId).IsRequired();
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.PetId).IsRequired();
            builder.Property(x => x.Title).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Description).IsRequired().HasMaxLength(1024);
            builder.Property(x => x.StatusId).IsRequired();

            builder.HasOne(p => p.Type).WithMany(u => u.PetListings).HasForeignKey(p => p.TypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.User).WithMany(u => u.PetListings).HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Pet).WithMany(u => u.PetListings).HasForeignKey(p => p.PetId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Status).WithMany(u => u.PetListings).HasForeignKey(p => p.StatusId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
