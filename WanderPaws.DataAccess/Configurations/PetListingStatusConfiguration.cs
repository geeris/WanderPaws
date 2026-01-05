using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WanderPaws.Domain.Entities;

namespace WanderPaws.DataAccess.Configurations
{
    public class PetListingStatusConfiguration : BaseActiveEntityConfiguration<PetListingStatus>
    {
        public override void ConfigureRules(EntityTypeBuilder<PetListingStatus> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(20);

            builder.HasMany(u => u.PetListings).WithOne(p => p.Status).HasForeignKey(p => p.StatusId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
