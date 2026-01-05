namespace WanderPaws.Domain.Entities
{
    public class Pet : BaseActiveEntity
    {
        public string Name { get; set; }
        public int OwnerId { get; set; }
        public int PetTypeId { get; set; }
        public int BreedId { get; set; }
        public int GenderId { get; set; }
        public int AgeId { get; set; }
        public int SizeId { get; set; }
        public string ImageUrl { get; set; }
        public string QrCodeId { get; set; }

        public virtual User Owner { get; set; }
        public virtual PetType PetType { get; set; }
        public virtual Breed Breed { get; set; }
        public virtual PetGender Gender { get; set; }
        public virtual PetAge Age { get; set; }
        public virtual PetSize Size { get; set; }

        public virtual ICollection<PetListing> PetListings { get; set; }
    }
}
