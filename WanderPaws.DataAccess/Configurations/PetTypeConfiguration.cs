using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WanderPaws.Domain.Entities;

namespace WanderPaws.DataAccess.Configurations
{
    public class PetTypeConfiguration : BaseActiveEntityConfiguration<PetType>
    {
        public override void ConfigureRules(EntityTypeBuilder<PetType> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(255);

            builder.HasMany(pt => pt.Pets).WithOne(p => p.PetType).HasForeignKey(p => p.PetTypeId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
        }
    }
}
