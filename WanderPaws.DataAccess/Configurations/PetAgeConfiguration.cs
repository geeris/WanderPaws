using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WanderPaws.Domain.Entities;

namespace WanderPaws.DataAccess.Configurations
{
    public class PetAgeConfiguration : BaseActiveEntityConfiguration<PetAge>
    {
        public override void ConfigureRules(EntityTypeBuilder<PetAge> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(16);

            builder.HasMany(a => a.Pets).WithOne(p => p.Age).HasForeignKey(p => p.AgeId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
        }
    }
}
