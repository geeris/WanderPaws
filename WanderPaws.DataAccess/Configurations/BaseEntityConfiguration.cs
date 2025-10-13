using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WanderPaws.Domain.Entities;

namespace WanderPaws.DataAccess.Configurations
{
    public abstract class BaseEntityConfiguration<TBaseEntity> : IEntityTypeConfiguration<TBaseEntity>
        where TBaseEntity : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<TBaseEntity> builder)
        {
            builder.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("GETDATE()");

            ConfigureRules(builder);
        }

        public abstract void ConfigureRules(EntityTypeBuilder<TBaseEntity> builder);
    }

    public abstract class BaseActiveEntityConfiguration<TBaseActiveEntity> : BaseEntityConfiguration<TBaseActiveEntity>
        where TBaseActiveEntity : BaseActiveEntity
    {
        public override void Configure(EntityTypeBuilder<TBaseActiveEntity> builder)
        {
            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

            base.Configure(builder);
        }
    }
}