using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WanderPaws.Domain.Entities;

namespace WanderPaws.DataAccess.Configurations
{
    public class PetConfiguration : BaseActiveEntityConfiguration<Pet>
    {
        public override void ConfigureRules(EntityTypeBuilder<Pet> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
            builder.Property(x => x.OwnerId).IsRequired();
            builder.Property(x => x.PetTypeId).IsRequired();
            builder.Property(x => x.BreedId).IsRequired();
            builder.Property(x => x.GenderId).IsRequired();
            builder.Property(x => x.AgeId).IsRequired();
            builder.Property(x => x.SizeId).IsRequired();
            builder.Property(x => x.ImageUrl).HasMaxLength(2048);
            builder.Property(x => x.QrCodeId).HasMaxLength(50);

            builder.HasOne(p => p.Owner).WithMany(u => u.Pets).HasForeignKey(p => p.OwnerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.PetType).WithMany(pt => pt.Pets).HasForeignKey(p => p.PetTypeId).OnDelete(deleteBehavior: DeleteBehavior.Restrict);
            builder.HasOne(p => p.Breed).WithMany(b => b.Pets).HasForeignKey(p => p.BreedId).OnDelete(deleteBehavior: DeleteBehavior.Restrict);
            builder.HasOne(p => p.Gender).WithMany(g => g.Pets).HasForeignKey(p => p.GenderId).OnDelete(deleteBehavior: DeleteBehavior.Restrict);
            builder.HasOne(p => p.Age).WithMany(g => g.Pets).HasForeignKey(p => p.AgeId).OnDelete(deleteBehavior: DeleteBehavior.Restrict);
            builder.HasOne(p => p.Size).WithMany(s => s.Pets).HasForeignKey(p => p.SizeId).OnDelete(deleteBehavior: DeleteBehavior.Restrict);

            builder.HasMany(u => u.PetListings).WithOne(p => p.Pet).HasForeignKey(p => p.PetId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
