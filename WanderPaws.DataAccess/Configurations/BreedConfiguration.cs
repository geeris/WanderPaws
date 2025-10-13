using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WanderPaws.Domain.Entities;

namespace WanderPaws.DataAccess.Configurations
{
    public class BreedConfiguration : BaseActiveEntityConfiguration<Breed>
    {
        public override void ConfigureRules(EntityTypeBuilder<Breed> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
            builder.Property(x => x.PetTypeId).IsRequired();

            builder.HasMany(b => b.Pets).WithOne(p => p.Breed).HasForeignKey(p => p.BreedId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
            builder.HasOne(b => b.PetType).WithMany(pt => pt.Breeds).HasForeignKey(b => b.PetTypeId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
        }
    }
}
