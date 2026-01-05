namespace WanderPaws.Domain.Entities
{
    public class PetListingStatus : BaseActiveEntity
    {
        public string Name { get; set; }

        public virtual ICollection<PetListing> PetListings { get; set; }
    }
}
