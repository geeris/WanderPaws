namespace WanderPaws.Domain.Entities
{
    public class PetListingType : BaseActiveEntity
    {
        public string Name { get; set; }

        public virtual ICollection<PetListing> PetListings { get; set; }
    }
}
