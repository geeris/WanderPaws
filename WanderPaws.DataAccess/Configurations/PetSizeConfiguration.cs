using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WanderPaws.Domain.Entities;

namespace WanderPaws.DataAccess.Configurations
{
    public class PetSizeConfiguration : BaseActiveEntityConfiguration<PetSize>
    {
        public override void ConfigureRules(EntityTypeBuilder<PetSize> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(16);

            builder.HasMany(s => s.Pets).WithOne(s => s.Size).HasForeignKey(p => p.SizeId).OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
        }
    }
}
