namespace WanderPaws.Domain.Entities
{
    public class PetListing : BaseActiveEntity
    {
        public int TypeId { get; set; } // lost / found
        public int UserId { get; set; }
        public int PetId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int StatusId { get; set; } // active / resolved/ closed
        public string ImageUrl { get; set; }

        public virtual PetListingType Type { get; set; }
        public virtual User User { get; set; }
        public virtual Pet Pet { get; set; }
        public virtual PetListingStatus Status { get; set; }
    }
}
