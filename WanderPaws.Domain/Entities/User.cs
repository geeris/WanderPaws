namespace WanderPaws.Domain.Entities
{
    public class User : BaseActiveEntity
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Municipality { get; set; }
        public int ZipCode { get; set; }

        public virtual ICollection<Pet> Pets { get; set; }
        public virtual ICollection<PetListing> PetListings { get; set; }
    }
}
