using Microsoft.EntityFrameworkCore;
using WanderPaws.Domain.Entities;

namespace WanderPaws.DataAccess
{
    public class WanderPawsContext : DbContext
    {
        public WanderPawsContext()
        {

        }

        public WanderPawsContext(DbContextOptions<WanderPawsContext> options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=GERI\SQLEXPRESS;Initial Catalog=WanderPaws;Integrated Security=True;Trust Server Certificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);

            modelBuilder.Entity<PetType>().HasData(
                new() { Id = 1, Name = "Dog" },
                new() { Id = 2, Name = "Cat" },
                new() { Id = 3, Name = "Bird" }
            );

            modelBuilder.Entity<Breed>().HasData(
                // Dogs
                new() { Id = 1, Name = "Labrador Retriever", PetTypeId = 1 },
                new() { Id = 2, Name = "German Shepherd", PetTypeId = 1 },
                new() { Id = 3, Name = "Golden Retriever", PetTypeId = 1 },
                new() { Id = 6, Name = "Mixed Breed", PetTypeId = 1 },
                new() { Id = 7, Name = "Unknown", PetTypeId = 1 },

                // Cats
                new() { Id = 8, Name = "Domestic Shorthair", PetTypeId = 2 },
                new() { Id = 9, Name = "Persian", PetTypeId = 2 },
                new() { Id = 10, Name = "Siamese", PetTypeId = 2 },
                new() { Id = 11, Name = "Maine Coon", PetTypeId = 2 },
                new() { Id = 13, Name = "Mixed Breed", PetTypeId = 2 },
                new() { Id = 14, Name = "Unknown", PetTypeId = 2 },

                // Birds
                new() { Id = 15, Name = "Budgerigar (Parakeet)", PetTypeId = 3 },
                new() { Id = 16, Name = "Canary", PetTypeId = 3 },
                new() { Id = 19, Name = "Parrot", PetTypeId = 3 },
                new() { Id = 20, Name = "Unknown", PetTypeId = 3 }
            );

            modelBuilder.Entity<PetGender>().HasData(
               new() { Id = 1, Name = "Male" },
               new() { Id = 2, Name = "Female" },
               new() { Id = 3, Name = "Unknown" }
           );

            modelBuilder.Entity<PetAge>().HasData(
               new() { Id = 1, Name = "Puppy" },
               new() { Id = 2, Name = "Young" },
               new() { Id = 3, Name = "Adult" },
               new() { Id = 4, Name = "Senior" }
           );

            modelBuilder.Entity<PetSize>().HasData(
                new() { Id = 1, Name = "Small" },
                new() { Id = 2, Name = "Medium" },
                new() { Id = 3, Name = "Large" },
                new() { Id = 4, Name = "Extra Large" }
            );

            modelBuilder.Entity<PetListingType>().HasData(
                new() { Id = 1, Name = "Lost" },
                new() { Id = 2, Name = "Found" }
            );

            modelBuilder.Entity<PetListingStatus>().HasData(
                new() { Id = 1, Name = "Active" },
                new() { Id = 2, Name = "Resolved" },
                new() { Id = 3, Name = "Closed" }
            );
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is BaseActiveEntity e)
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            e.CreatedAt = DateTime.Now;
                            e.ModifiedAt = null;
                            e.DeletedAt = null;
                            e.IsActive = true;
                            break;

                        case EntityState.Modified:
                            e.ModifiedAt = DateTime.Now;
                            break;
                    }
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Pet> Pets { get; set; }
        public DbSet<PetType> PetTypes { get; set; }
        public DbSet<Breed> Breeds { get; set; }
        public DbSet<PetGender> PetGenders { get; set; }
        public DbSet<PetAge> PetAges { get; set; }
        public DbSet<PetSize> PetSizes { get; set; }

        public DbSet<PetListing> PetListings { get; set; }
        public DbSet<PetListingType> PetListingTypes { get; set; }
        public DbSet<PetListingStatus> PetListingStatuses { get; set; }
    }
}
