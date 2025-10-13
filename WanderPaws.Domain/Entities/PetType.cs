namespace WanderPaws.Domain.Entities
{
    public class PetType : BaseActiveEntity
    {
        public string Name { get; set; }

        public virtual ICollection<Pet> Pets { get; set; }
        public virtual ICollection<Breed> Breeds { get; set; }
    }
}
