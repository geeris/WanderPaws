using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WanderPaws.Domain.Entities;

namespace WanderPaws.DataAccess.Configurations
{
    public class PetGenderConfiguration : BaseActiveEntityConfiguration<PetGender>
    {
        public override void ConfigureRules(EntityTypeBuilder<PetGender> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(16);

            builder.HasMany(pg => pg.Pets).WithOne(p => p.Gender).HasForeignKey(p => p.GenderId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
        }
    }
}
