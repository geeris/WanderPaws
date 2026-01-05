using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WanderPaws.Domain.Entities;

namespace WanderPaws.DataAccess.Configurations
{
    public class PetListingTypeConfiguration : BaseActiveEntityConfiguration<PetListingType>
    {
        public override void ConfigureRules(EntityTypeBuilder<PetListingType> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(10);

            builder.HasMany(u => u.PetListings).WithOne(p => p.Type).HasForeignKey(p => p.TypeId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
